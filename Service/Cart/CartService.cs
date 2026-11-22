using AutoMapper;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Cart;
using Infrastructure.Shared.Dto.FactorDto;
using Microsoft.EntityFrameworkCore;
using RabbitMQHelper.Contract;
using Repository;
using Repository.ECommerce.UnitOfWork;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Newtonsoft.Json;

namespace Service.Cart;

public class CartService : ICartService
{
    private readonly IECommerceUnitOfWork _ecommerceUnitOfWork;
    private readonly IMapper _mapper;
    private readonly IQueuePool _queueClient;

    public CartService(
        IECommerceUnitOfWork ecommerceUnitOfWork,
        IMapper mapper,
        IQueuePool queueClient)
    {
        _ecommerceUnitOfWork = ecommerceUnitOfWork;
        _mapper = mapper;
        _queueClient = queueClient;
    }


    public async Task<FactorResponseDto> AddProductToCart(CartRequestDto cartRequest, CurrentUser currentUser)
    {
        //using (var transaction = _ecommerceUnitOfWork.GetDbContext().Database.BeginTransaction())
        try
        {
            var user = _ecommerceUnitOfWork.PersonRepository.FindByCondition(x => x.UserId == currentUser.UserId).FirstOrDefault();

            var activeFactor = _ecommerceUnitOfWork.FactorRepository
                .FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId == null)
                .Include(x => x.FactorDetails).SingleOrDefault();

            //  اگر فاکتور فعال نداشت یک فاکتور فعال ایجاد شود 
            if (activeFactor == null)
            {
                Entities.Models.ECommerce.Factor factor = new Entities.Models.ECommerce.Factor();
                factor.FactorDate = DateTime.Now; factor.Amount = 0; factor.Discount = 0;
                factor.FactorName = "فاکتور فروش به " + user.Name + " " + user.Family;
                factor.FactorCode = Infrastructure.Common.Utility.RandomCode.GenerateRandomCode(8);
                factor.EntityId = currentUser.UserId;
                factor.CreatedUser = currentUser.UserId;
                factor.Status = "DRAFT"; 
                _ecommerceUnitOfWork.FactorRepository.Create(factor);
                await _ecommerceUnitOfWork.Save();
                activeFactor = factor;
            }

            foreach (var item in activeFactor!.FactorDetails)
            {
                if (item.ProductId == cartRequest.ProductId)
                {
                    //throw new Exception("Validation Error : این کالا در سبد خرید موجود است : course already exists in basket");
                    item.Count += 1;
                }
            }

            var product = _ecommerceUnitOfWork.ProductRepository.FindByCondition(x => x.Id == cartRequest.ProductId && x.IsActive == true )
                    .FirstOrDefault();

            if (product == null || product.Count < 1)
            {
                throw new Exception("Validation Error : این کالا وجود ندارد : this product does not exist");
            }

            Entities.Models.ECommerce.FactorDetail factorDetail = new Entities.Models.ECommerce.FactorDetail();
            factorDetail.FactorId = activeFactor.Id;
            factorDetail.ProductId = product.Id;

            activeFactor.FactorDetails.Add(factorDetail);

            _ecommerceUnitOfWork.FactorRepository.Update(activeFactor);
            await _ecommerceUnitOfWork.Save();
            //transaction.Commit();
            return _mapper.Map<FactorResponseDto>(activeFactor);
        }
        catch (Exception ex)
        {
            //transaction.Rollback();
            throw ex;
        }
    }
    public async Task<FactorResponseDto> RemoveProductFromCart(CartRequestDto cartRequest, CurrentUser currentUser)
    {
        //using (var transaction = _ecommerceUnitOfWork.GetDbContext().Database.BeginTransaction())
        try
        {
            var activeFactor = _ecommerceUnitOfWork.FactorRepository
                .FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId == null)
                .Include(x => x.FactorDetails).FirstOrDefault();

            if (activeFactor == null)
            {
                throw new Exception("Validation Error : هیچ سبد خرید فعالی برای این کاربر وجود ندارد : there is no active factor exist for this user.");
            }

            var purchasedCourses = _ecommerceUnitOfWork.FactorRepository.FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId != null)
                .Include(x => x.FactorDetails).ThenInclude(x => x.Product).SelectMany(x => x.FactorDetails).Select(x => x.Product).ToList();

            if (!activeFactor.FactorDetails.Any(x => x.ProductId == cartRequest.ProductId))
            {
                throw new Exception("Validation Error : شما نمیتوانید کالایی که در سبد خرید وجود ندارد را حذف کنید : can not remove product which not exists in the cart.");
            }

            foreach (var item in activeFactor!.FactorDetails)
            {
                if (item.ProductId == cartRequest.ProductId)
                {
                    if (item.Count > 1) {
                        item.Count -= 1; 
                    }
                    else { 
                        _ecommerceUnitOfWork.FactorDetailRepository.Delete(item);
                    }
                }
            }
            await _ecommerceUnitOfWork.Save();

            activeFactor = _ecommerceUnitOfWork.FactorRepository
                .FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId == null)
                .Include(x => x.FactorDetails).SingleOrDefault();

            //transaction.Commit();
            return _mapper.Map<FactorResponseDto>(activeFactor);
        }
        catch (Exception ex)
        {
            //transaction.Rollback();
            throw ex;
        }
    }
    public async Task<FactorResponseDto> GetCartStatus(CurrentUser currentUser)
    {
        //using (var transaction = _ecommerceUnitOfWork.GetDbContext().Database.BeginTransaction())
        try
        {
            var activeFactor = _ecommerceUnitOfWork.FactorRepository
                .FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId == null)
                .Include(x => x.FactorDetails).FirstOrDefault();

            if (activeFactor == null)
            {
                throw new Exception("Validation Error : هیچ سبد خرید  فعالی برای این کاربر وجود ندارد : there is no active factor exist for this user.");
            }
            //transaction.Commit();
            return _mapper.Map<FactorResponseDto>(activeFactor);
        }
        catch (Exception ex)
        {
            //transaction.Rollback();
            throw ex;
        }
    }
    public async Task<FactorResponseDto> ClearCart(CurrentUser currentUser)
    {
        //using (var transaction = _ecommerceUnitOfWork.GetDbContext().Database.BeginTransaction())
        try
        {
            var activeFactor = _ecommerceUnitOfWork.FactorRepository
                .FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId == null)
                .Include(x => x.FactorDetails).FirstOrDefault();

            if (activeFactor == null)
            {
                throw new Exception("Validation Error : هیچ سبد خرید فعالی برای این کاربر وجود ندارد : there is no active factor exist for this user.");
            }
            var itemsToDelete = activeFactor.FactorDetails;
            _ecommerceUnitOfWork.FactorDetailRepository.DeleteRange(itemsToDelete);

            _ecommerceUnitOfWork.FactorRepository.Update(activeFactor);

            await _ecommerceUnitOfWork.Save();

            activeFactor = _ecommerceUnitOfWork.FactorRepository
                .FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId == null)
                .Include(x => x.FactorDetails).SingleOrDefault();

            //transaction.Commit();
            return _mapper.Map<FactorResponseDto>(activeFactor);
        }
        catch (Exception ex)
        {
            //transaction.Rollback();
            throw ex;
        }
    }
    public async Task<bool> ConfirmCart(CurrentUser currentUser)
    {
        using (var transaction = _ecommerceUnitOfWork.GetDbContext().Database.BeginTransaction())
            try
            {
                var activeFactor = _ecommerceUnitOfWork.FactorRepository
                    .FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId == null)
                    .Include(x => x.FactorDetails).SingleOrDefault();

                if (activeFactor == null)
                {
                    throw new Exception("Validation Error : هیچ سبد خرید فعالی برای این کاربر وجود ندارد : there is no active factor exist for this user.");
                }

                if (activeFactor.DocumentId != null)
                {
                    throw new Exception("Validation Error : تراکنش تکراری وجود دارد : Duplicate transaction detected.");
                }

                foreach (var item in activeFactor.FactorDetails)
                {
                    var product = await (_ecommerceUnitOfWork.GetDbContext() as ECommerceContext).Products
                        .FromSqlRaw(
                            "SELECT * FROM Products WITH (UPDLOCK, ROWLOCK) WHERE Id = {0}",
                            item.ProductId)
                        .SingleAsync();

                    if (product.Count <= item.Count)
                        throw new InvalidOperationException("Product is out of stock.");

                    product.Count = product.Count - item.Count;
                    _ecommerceUnitOfWork.ProductRepository.Update(product);
                }

                activeFactor.DocumentId = 1;
                activeFactor.Status = "ACCEPTED";
                _ecommerceUnitOfWork.FactorRepository.Update(activeFactor);
                await _ecommerceUnitOfWork.Save();
                transaction.Commit();
                _queueClient.QueuePublish(RabbitMQHelper.Config.VirtualHostType.command, "FactorAccepted", null, JsonConvert.SerializeObject(activeFactor), connectionPool: true);
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                try
                {
                    var activeFactor = _ecommerceUnitOfWork.FactorRepository
                    .FindByCondition(x => x.EntityId == currentUser.UserId && x.DocumentId == null)
                    .Include(x => x.FactorDetails).SingleOrDefault();
                    activeFactor.DocumentId = 1;
                    activeFactor.Status = "REJECTED";
                    _ecommerceUnitOfWork.FactorRepository.Update(activeFactor);
                    await _ecommerceUnitOfWork.Save();
                    _queueClient.QueuePublish(RabbitMQHelper.Config.VirtualHostType.command, "FactorRejected", null, JsonConvert.SerializeObject(activeFactor), connectionPool: true);
                }
                catch (Exception ex2) { return false;  }
                return false;
            }
    }
}
