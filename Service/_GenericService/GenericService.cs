using AutoMapper;
using ElasticSearch;
using Entities.Models;
using Infrastructure.Common;
using Infrastructure.Contracts;
using Infrastructure.Shared.Dto.Person;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.ECommerce.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.GenericService;

public abstract class GenericService<TEntityIn, TEntityOut, T > : IGenericService<TEntityIn, TEntityOut> 
    where TEntityIn : class where TEntityOut : class
    where T : BaseEntity
{
    protected IECommerceUnitOfWork _ECommerceUnitOfWork;
    protected IMapper _mapper;
    protected ECommerceContext _ECommerceContext;
    protected Infrastructure.Common.RepositoryBase<T, ECommerceContext> _repository;
    public GenericService(IECommerceUnitOfWork ECommerceUnitOfWork, IMapper mapper)
    {
        _ECommerceUnitOfWork = ECommerceUnitOfWork;
        _mapper = mapper;
        _ECommerceContext = ECommerceUnitOfWork.GetDbContext() as ECommerceContext;
    }
    public virtual async Task<Tuple<List<TEntityOut>, long>> Get(int pageNo, int pageCount)
    {
        //throw new NotImplementedException();
        return new Tuple<List<TEntityOut>, long>
            (
            _mapper.Map<List<TEntityOut>>(
                _repository.FindAll().Skip((pageNo) * pageCount).Take(pageCount).ToList())
                ,
                _repository.FindAll().Count()
            );
    }
    public virtual async Task<TEntityOut> GetById(long id)
    {
        return _mapper.Map<TEntityOut>(
            await _repository.Find(id));
    }

    public virtual async Task<TEntityOut> Create(TEntityIn model)
    {
        var entity = _mapper.Map<T>(model);
        _repository.Create(entity);
        _repository.SaveChanges();
        return _mapper.Map<TEntityOut>(entity);
    }
    public virtual async Task<TEntityOut> Update(TEntityIn model)
    {
        var entity = _mapper.Map<T>(model);
        _repository.Update(entity);
        _repository.SaveChanges();
        return _mapper.Map<TEntityOut>(entity);
    }
    public virtual async Task<TEntityOut> Delete(TEntityIn model)
    {
        var entity = _mapper.Map<T>(model);
        _repository.Delete(entity);
        _repository.SaveChanges();
        return _mapper.Map<TEntityOut>(entity);
    }
    public virtual async Task Patch(string propertyName, object value, long id)
    {
        //throw new NotImplementedException();
        var entry = _repository.FindAll().FirstOrDefault(x => x.Id == id);
        var newValue = Convert.ChangeType(value, _ECommerceUnitOfWork.GetDbContext().Entry(entry).Property(propertyName).Metadata.ClrType);
        _ECommerceUnitOfWork.GetDbContext().Entry(entry).Property(propertyName).CurrentValue = newValue;
        _ECommerceUnitOfWork.GetDbContext().Entry(entry).State = EntityState.Modified;
        await _ECommerceUnitOfWork.Save();
    }
}
