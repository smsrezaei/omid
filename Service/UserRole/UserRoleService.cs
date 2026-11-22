using AutoMapper;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.UserRole;
using Repository.ECommerce.UnitOfWork;

namespace Service.UserRole;

public class UserRoleService : IUserRoleService
{
    private readonly IECommerceUnitOfWork _BiUnitOfWork;
    private readonly IMapper _mapper;
    public UserRoleService(IECommerceUnitOfWork BiUnitOfWork, IMapper mapper)
    {
        _BiUnitOfWork = BiUnitOfWork;
        _mapper = mapper;
    }

    public async Task<Tuple<List<UserRoleDto>, long>> Get(int pageNo, int pageCount)
    {
        return new Tuple<List<UserRoleDto>, long>
            (
            _mapper.Map<List<UserRoleDto>>(
            _BiUnitOfWork.UserRoleRepository.FindAll().Skip((pageNo) * pageCount).Take(pageCount).ToList())
            ,
            _BiUnitOfWork.UserRoleRepository.FindAll().Count());
    }
    public async Task<UserRoleDto> GetById(long id)
    {
        return _mapper.Map<UserRoleDto>(
            await _BiUnitOfWork.UserRoleRepository.Find(id));
    }
    public async Task<UserRoleDto> Create(UserRoleDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.UserRole>(model);
        _BiUnitOfWork.UserRoleRepository.Create(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<UserRoleDto>(entity);
    }
    public async Task<UserRoleDto> Update(UserRoleDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.UserRole>(model);
        _BiUnitOfWork.UserRoleRepository.Update(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<UserRoleDto>(entity);
    }
    public async Task<UserRoleDto> Delete(UserRoleDto model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.UserRole>(model);
        _BiUnitOfWork.UserRoleRepository.Delete(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<UserRoleDto>(entity);
    }
}
