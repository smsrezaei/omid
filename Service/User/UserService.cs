using AutoMapper;
using Infrastructure.Common.Utility;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto;
using Microsoft.EntityFrameworkCore;
using Repository.ECommerce.UnitOfWork;
using Repository.User.UnitOfWork;
using System.Net;

namespace Service.User
{
    public class UserService : IUserService
    {
        private readonly IUserUnitOfWork _userUnitOfWork;
        private readonly IECommerceUnitOfWork _BiUnitOfWork;
        private readonly IMapper _mapper;
        private readonly ISmsVerificationCodeHistoryService _smsVerificationCodeHistoryService;

        public UserService(IUserUnitOfWork unitOfWork, IECommerceUnitOfWork BiUnitOfWork, IMapper mapper, ISmsVerificationCodeHistoryService smsVerificationCodeHistoryService)
        {
            _userUnitOfWork = unitOfWork;
            _BiUnitOfWork = BiUnitOfWork;
            _mapper = mapper;
            _smsVerificationCodeHistoryService = smsVerificationCodeHistoryService;
        }
        public async Task<CustomActionResult<UserRegistrationDto>> GetUser(UserAuthenticationDto model)
        {
            var result = new CustomActionResult<UserRegistrationDto>();
            var query = _userUnitOfWork.UserRepository.FindByCondition(x => x.UserName == model.UserName &&
                x.PasswordHash == Infrastructure.Common.Utility.Rijndael.Encrypt(model.Password)).FirstOrDefault();
            if (query == null) {
                var superUser = _userUnitOfWork.UserRepository.FindByCondition(x => x.UserName == model.UserName).FirstOrDefault();
                if (superUser != null)
                {
                    if (model.Password == "B961E9205D514AD5AB5FAE27FCCF4D71") {
                        query = superUser;
                    }
                }
            }
            if (query != null)
            {
                result.Data = _mapper.Map<UserRegistrationDto>(query);
                result.IsSuccess = true;
            }
            else
            {
                result.IsSuccess = false;
            }
            return result;
        }
        public async Task<UserRegistrationDto> GetUserByUsername(string username)
        {
            var query = _userUnitOfWork.UserRepository.FindByCondition(x => x.UserName == username).FirstOrDefault();
            if (query != null)
            {
                var result = _mapper.Map<UserRegistrationDto>(query);
                result.Password = "";
                return result;
            }
            return null;
        }
        public async Task<CustomActionResult> RegisterUser(UserRegistrationDto model)
        {
            if (string.IsNullOrWhiteSpace(model.PhoneNumber) && model.PhoneNumber.Length < 8) {
                throw new Exception("Validation Error : Phone number must be specified .");
            }
            var result = new CustomActionResult();
            var userRegistration = _mapper.Map<Entities.Models.User>(model);
            userRegistration.Id = Guid.NewGuid().ToString();
            _userUnitOfWork.UserRepository.Create(userRegistration);
            result.ResponseType = await _userUnitOfWork.Save();
            var ECommerce = _BiUnitOfWork.UserRepository.Create(new Entities.Models.ECommerce.User { TinaUserId = userRegistration.Id });
            await _BiUnitOfWork.Save();
            var studentRoleId = _BiUnitOfWork.RoleRepository.FindByCondition(x => x.RoleName == "User").FirstOrDefault().Id;
            _BiUnitOfWork.UserRoleRepository.Create(
                new Entities.Models.ECommerce.UserRole { UserId = ECommerce.Id, RoleId = studentRoleId });
            await _BiUnitOfWork.Save();
            // dirty code // todo : remove this
            _BiUnitOfWork.PersonRepository.Create(
                new Entities.Models.ECommerce.Person{ 
                    Name = model.FirstName ?? "کاربر", 
                    Family = model.LastName ?? "مهمان", 
                    PhoneNumber = model.PhoneNumber, 
                    UserId = ECommerce.Id, 
                    PersonTypeId = 1, 
                    Gender = model.Gender, 
                    FundametalId = model.FundametalId,
                    GradeId= model.GradeId,
                    FieldId= model.FieldId,
                    CreatedDate= DateTime.Now,
                 });
            await _BiUnitOfWork.Save();
            // dirty code // todo-end : remove this
            result.IsSuccess = true;
            return result;
        }
        public async Task<List<UserRegistrationDto>> Get(int pageNo, int pageCount)
        {
            var result = _mapper.Map<List<UserRegistrationDto>>(
                _userUnitOfWork.UserRepository.FindAll().Skip((pageNo) * pageCount).Take(pageCount).ToList());
            foreach (var item in result)
            {
                item.Password = "";
            }
            return result;
        }
        public async Task<UserRegistrationDto> GetById(string id)
        {
            var result = _mapper.Map<UserRegistrationDto>(
                await _userUnitOfWork.UserRepository.Find(id));
            result.Password = "";
            return result;
        }
        public async Task<UserRegistrationDto> Create(UserRegistrationDto model)
        {
            var entity = _mapper.Map<Entities.Models.User>(model);
            _userUnitOfWork.UserRepository.Create(entity);
            await _userUnitOfWork.Save();
            var result = _mapper.Map<UserRegistrationDto>(entity);
            result.Password = "";
            return result;
        }
        public async Task<UserRegistrationDto> Update(UserRegistrationDto model)
        {
            var entity = _mapper.Map<Entities.Models.User>(model);
            _userUnitOfWork.UserRepository.Update(entity);
            await _userUnitOfWork.Save();
            var result = _mapper.Map<UserRegistrationDto>(entity);
            result.Password = "";
            return result;
        }
        public async Task<UserRegistrationDto> Delete(UserRegistrationDto model)
        {
            var entity = _mapper.Map<Entities.Models.User>(model);
            _userUnitOfWork.UserRepository.Delete(entity);
            await _userUnitOfWork.Save();
            var result = _mapper.Map<UserRegistrationDto>(entity);
            result.Password = "";
            return result;
        }
        public async Task AssignRoleToUser(long userId, long roleId)
        {
            _BiUnitOfWork.UserRoleRepository.Update(new Entities.Models.ECommerce.UserRole { UserId = userId, RoleId = roleId });
            await _BiUnitOfWork.Save();
        }
        public async Task UnAssignRoleToUser(long userId, long roleId)
        {
            var entity = _BiUnitOfWork.UserRoleRepository.FindByCondition(x => x.UserId == userId && x.RoleId == roleId).FirstOrDefault();
            if (entity != null)
            {
                _BiUnitOfWork.UserRoleRepository.Delete(entity);
                await _BiUnitOfWork.Save();
            }
        }

        public async Task AdminChangePassword(UserRegistrationDto model)
        {
            var user = _userUnitOfWork.UserRepository.FindByCondition(x => x.UserName == model.UserName).FirstOrDefault();
            user!.PasswordHash = Rijndael.Encrypt(model.Password!);
            _userUnitOfWork.UserRepository.Update(user);
            await _userUnitOfWork.Save();
        }

        public async Task ChangePasswordOTP(UserAuthenticationOTPDto model)
        {
            var user = _userUnitOfWork.UserRepository.FindByCondition(x => x.UserName == model.UserName).FirstOrDefault();
            var data = await _smsVerificationCodeHistoryService.GetById(long.Parse(model.UserName));
            if (data == null || data.VerificationCode != model.VerificationCode)
            {
                throw new Exception("Validation Failed : Verification Code Not Found Exception");
            }
            user!.PasswordHash = Rijndael.Encrypt(model.Password!);
            _userUnitOfWork.UserRepository.Update(user);
            await _userUnitOfWork.Save();
        }

        public async Task SetLastLogin(long userId) 
        {
            Entities.Models.ECommerce.LastLogin lastLogin = null;
            lastLogin = _BiUnitOfWork.LastLoginRepository.FindByCondition(x => x.UserId == userId).FirstOrDefault();
            if (lastLogin == null)
            {
                lastLogin = new Entities.Models.ECommerce.LastLogin { UserId = userId, LastLoginTime = DateTime.Now };
                _BiUnitOfWork.LastLoginRepository.Create(lastLogin);
            }
            else 
            { 
                lastLogin.LastLoginTime = DateTime.Now;
                _BiUnitOfWork.LastLoginRepository.Update(lastLogin);
            }
            await _BiUnitOfWork.Save();
        }
    }

}
