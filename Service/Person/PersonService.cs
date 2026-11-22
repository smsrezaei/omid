using AutoMapper;
using Infrastructure.Common.Utility;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Person;
using Microsoft.EntityFrameworkCore;
using Nest;
using Repository;
using Repository.ECommerce.UnitOfWork;

namespace Service.Person;

public class PersonService : IPersonService
{
    private readonly IECommerceUnitOfWork _BiUnitOfWork;
    private readonly IMapper _mapper;

    public PersonService(IECommerceUnitOfWork BiUnitOfWork, IMapper mapper)
    {
        _BiUnitOfWork = BiUnitOfWork;
        _mapper = mapper;
    }
    public async Task<Tuple<List<PersonResponseDto>, long>> Get(int pageNo, int pageCount)
    {
        //var data = _BiUnitOfWork.PersonRepository.FindAll().ToList();

        return new Tuple<List<PersonResponseDto>, long>
            (
            _mapper.Map<List<PersonResponseDto>>(
            _BiUnitOfWork.PersonRepository.FindAll().Where(x => x.DeletedUser == null).Skip((pageNo) * pageCount).Take(pageCount).ToList())
            ,
            _BiUnitOfWork.PersonRepository.FindAll().Where(x => x.DeletedUser == null).Count()
            );
    }
    public async Task<PersonResponseDto> GetById(long id)
    {
        return _mapper.Map<PersonResponseDto>(
            await _BiUnitOfWork.PersonRepository.Find(id));
    }
    public async Task<PersonResponseDto> GetByUserId(long id)
    {
        return _mapper.Map<PersonResponseDto>(
            _BiUnitOfWork.PersonRepository.FindByCondition(x=>x.UserId==id).FirstOrDefault());
    }
    public async Task<List<PersonResponseDto>> GetByPhoneNumber(string phoneNumber)
    {
        var users = _BiUnitOfWork.PersonRepository
            .FindByCondition(y => y.PhoneNumber == phoneNumber && y.IsActive== true && y.DeletedDate==null).ToList();
        return _mapper.Map<List<PersonResponseDto>>(users);
    }

    public async Task<Tuple<List<PersonResponseDto>, long>> GetDeletedPerson(int pageNo, int pageCount)
    {
        //var data = _BiUnitOfWork.PersonRepository.FindAll().ToList();

        return new Tuple<List<PersonResponseDto>, long>
            (
            _mapper.Map<List<PersonResponseDto>>(
            _BiUnitOfWork.PersonRepository.FindAll().Where(x => x.DeletedUser != null).Skip((pageNo) * pageCount).Take(pageCount).ToList())
            ,
            _BiUnitOfWork.PersonRepository.FindAll().Where(x => x.DeletedUser != null).Count()
            );
    }
    public async Task<PersonResponseDto> Create(PersonRequestDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.Person> (model);
        _BiUnitOfWork.PersonRepository.Create(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<PersonResponseDto>(entity);
    }
    public async Task<PersonResponseDto> Update(PersonRequestDto model)
    {
        var item = await this.GetById(model.Id);
        model.PhoneNumber = item.PhoneNumber;
        model.CreatedDate = item.CreatedDate;

        var entity = _mapper.Map<Entities.Models.ECommerce.Person>(model);
        _BiUnitOfWork.PersonRepository.Update(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<PersonResponseDto>(entity);
    }
    public async Task<PersonResponseDto> UpdateRegistrationInfo(UpdateRegistrationInfoRequestDto model) {
        var person = await _BiUnitOfWork.PersonRepository.Find(model.Id);
        person.Name = model.Name;
        person.Family = model.Family;
        person.Gender = model.Gender;
        person.IsComplete = model.IsComplete;
        
        if (model.FundametalId!=null ) person.FundametalId= model.FundametalId;
        if (model.GradeId != null) person.GradeId= model.GradeId;
        if (model.FieldId != null) person.FieldId= model.FieldId;

        _BiUnitOfWork.PersonRepository.Update(person);
        await _BiUnitOfWork.Save();
        return _mapper.Map<PersonResponseDto>(person);
    }
    public async Task<PersonResponseDto> Delete(PersonRequestDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.Person>(model);
        _BiUnitOfWork.PersonRepository.Delete(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<PersonResponseDto>(entity);
    }

    public async Task Patch(string propertyName, object value, long id)
    {
        var entry = (_BiUnitOfWork.GetDbContext() as ECommerceContext).People.FirstOrDefault(x => x.Id == id);
        Type t = _BiUnitOfWork.GetDbContext().Entry(entry).Property(propertyName).Metadata.ClrType;
        var newValue = ChangeTypeUtility.ChangeType(value, t);
        _BiUnitOfWork.GetDbContext().Entry(entry).Property(propertyName).CurrentValue = newValue;
        _BiUnitOfWork.GetDbContext().Entry(entry).State = EntityState.Modified;
        await _BiUnitOfWork.Save();
    }
}
// https://stackoverflow.com/questions/73884876/update-column-value-in-entityframework
// context.Entry(entity).Property(propertyName).CurrentValue = someValue;