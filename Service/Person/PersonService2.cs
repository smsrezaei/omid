using AutoMapper;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Person;
using Microsoft.EntityFrameworkCore;
using Nest;
using Repository.ECommerce;
using Repository.ECommerce.UnitOfWork;

namespace Service.Person;

public class PersonService2 : GenericService.GenericService<PersonRequestDto, PersonResponseDto, Entities.Models.ECommerce.Person>, IPersonService
{
    public PersonService2(IECommerceUnitOfWork ECommerceUnitOfWork, IMapper mapper) : base(ECommerceUnitOfWork, mapper)
    {
        _ECommerceUnitOfWork = ECommerceUnitOfWork;
        _mapper = mapper;
        _repository = new PersonRepository(_ECommerceContext);
    }
    public async Task<PersonResponseDto> GetByUserId(long id)
    {
        return _mapper.Map<PersonResponseDto>(
            _ECommerceUnitOfWork.PersonRepository.FindByCondition(x => x.UserId == id).FirstOrDefault());
    }
    public async Task<Tuple<List<PersonResponseDto>, long>> GetByCompanyId(long id)
    {
        return new Tuple<List<PersonResponseDto>, long>
    (
        _mapper.Map<List<PersonResponseDto>>(
            _ECommerceUnitOfWork.PersonRepository.FindByCondition(x => x.CompanyId == id).ToList()),
            _ECommerceUnitOfWork.PersonRepository.FindByCondition(x => x.CompanyId == id).Count());
    }
    public async Task<Tuple<List<PersonResponseDto>, long>> GetDeletedPerson(int pageNo, int pageCount)
    {

        return new Tuple<List<PersonResponseDto>, long>
            (
            _mapper.Map<List<PersonResponseDto>>(
            _ECommerceUnitOfWork.PersonRepository.FindAll().Where(x => x.DeletedUser != null).Skip((pageNo) * pageCount).Take(pageCount).ToList())
            ,
            _ECommerceUnitOfWork.PersonRepository.FindAll().Where(x => x.DeletedUser != null).Count()
            );
    }

    public Task<List<PersonResponseDto>> GetByPhoneNumber(string phoneNumber)
    {
        throw new NotImplementedException();
    }

    public Task<PersonResponseDto> UpdateRegistrationInfo(UpdateRegistrationInfoRequestDto model)
    {
        throw new NotImplementedException();
    }
}
