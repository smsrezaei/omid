using AutoMapper;
using Infrastructure.Common.ElasticSearch.Contract;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Permission;
using RedisCache.RedisRepository;
using Repository.ECommerce.UnitOfWork;

namespace Service.Permission;

public class PermissionService : IPermissionService
{
    private readonly IECommerceUnitOfWork _BiUnitOfWork;
    private readonly IMapper _mapper;
    private readonly IPermissionRedisRepository _permissionRedisRepository;
    /*private readonly IPermissionDtoDocumentRepository _permissionDtoDocumentRepository;*/
    public PermissionService(
        IECommerceUnitOfWork BiUnitOfWork,
        IMapper mapper,
        IPermissionRedisRepository permissionRedisRepository
        /*IPermissionDtoDocumentRepository permissionDtoDocumentRepository*/
        )
    {
        _BiUnitOfWork = BiUnitOfWork;
        _mapper = mapper;
        _permissionRedisRepository = permissionRedisRepository;
        /*_permissionDtoDocumentRepository = permissionDtoDocumentRepository;*/
    }
    public async Task<List<PermissionDto>> Get()
    {
        var data = new List<PermissionDto>();
        try { 
            data = (List<PermissionDto>)_permissionRedisRepository.GetAll(); 
        }catch(Exception ex) { Console.WriteLine(ex.Message); }
        if (data == null || data.Count == 0) {
            var result = _BiUnitOfWork.PermissionRepository.FindAll().ToList();
            data = _mapper.Map<List<PermissionDto>>(result);
            try{ 
                _permissionRedisRepository.BulkSave(data, DateTime.Now.AddHours(1).TimeOfDay); 
            } catch (Exception ex) { Console.WriteLine(ex.Message); }
        }
        /*
        var elasticData = await _permissionDtoDocumentRepository.GetAsync(data.FirstOrDefault().Id, CancellationToken.None);
        if (elasticData == null)
        {
            var x = _mapper.Map<PermissionDtoDocument>(data.FirstOrDefault());
            x.Id = data.FirstOrDefault().Id;
            await _permissionDtoDocumentRepository.AddAsync(x, CancellationToken.None);
        }
        //var elasticData2 = await _permissionDtoDocumentRepository.GetAllAsync( CancellationToken.None);
        */
        return data;
    }
}
