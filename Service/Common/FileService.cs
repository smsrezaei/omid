using AutoMapper;
using CDNManager;
using CDNManager.Config;
using CDNManager.Contract;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Person;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Nest;
using Repository.ECommerce.UnitOfWork;

namespace Service.Common;

public class FileService : IFileService
{
    private readonly IECommerceUnitOfWork _BiUnitOfWork;
    private readonly IMapper _mapper;
    private readonly IMinIoService _minIoService;
    private readonly IFtpService _ftpService; 
    private readonly ISFTPManager _sFTPManager ;
    private readonly IOptions<FtpConfig> _options;
    public FileService(
        IECommerceUnitOfWork BiUnitOfWork, 
        IMapper mapper, 
        IMinIoService minIoService,
        IFtpService ftpService,
        ISFTPManager sFTPManager,
        IOptions<FtpConfig> options
        )
    {
        _BiUnitOfWork = BiUnitOfWork;
        _mapper = mapper;
        _minIoService = minIoService;
        _ftpService = ftpService;
        _sFTPManager = sFTPManager;
        _options = options;
    }

    public async Task<FileArchiveModel> GetFileById(long id)
    {
        FileArchiveModel result = _mapper.Map<FileArchiveModel>(await _BiUnitOfWork.FileRepository.Find(id));
        result.FileContent = "";
        return result;
    }
    public async Task<FileArchiveModel> GetFileByIdWithContent(long id)
    {
        FileArchiveModel result = _mapper.Map<FileArchiveModel>(await _BiUnitOfWork.FileRepository.Find(id));
        //result.FileContent = "";
        return result;
    }
    public async Task<FileArchiveModel> Create(FileArchiveModel model)
    {
        var entity = _mapper.Map<Entities.Models.ECommerce.File>(model);
        entity.FileExtension = Path.GetExtension(model.FileUrl);
        entity.FileContent = model.FileContent??"";
        _BiUnitOfWork.FileRepository.Create(entity);
        await _BiUnitOfWork.Save();
        return _mapper.Map<FileArchiveModel>(entity);
    }
    public async Task<List<FileArchiveModel>> UploadFiles(List<FileArchiveModel> filesToUpload)
    {
        List<FileArchiveModel> result = new List<FileArchiveModel>();
        foreach (var item in filesToUpload)
        {
            var fileEntity = _mapper.Map<Entities.Models.ECommerce.File>(item);
            var fileUrl = Guid.NewGuid().ToString().Replace("-","") + item.FileExtension;
            //fileEntity.FileUrl = await _minIoService.UploadImageAsync("file-bucket", item.FileType, item.FileExtension, item.FileName, item.FileContent);
            //await _ftpService.UploadFile(fileUrl, item.FileContent);
            _ = await _sFTPManager.UploadFile(fileUrl, item.FileContent);
            fileEntity.FileUrl = _options.Value.LandingURL + fileUrl;
            if (fileEntity.FileUrl != null && fileEntity.FileUrl.IndexOf("?") > 0 ) fileEntity.FileUrl = fileEntity.FileUrl.Substring(0, fileEntity.FileUrl.IndexOf("?"));
            fileEntity.FileContent = "";
            var entity = _BiUnitOfWork.FileRepository.Create(fileEntity);
            await _BiUnitOfWork.Save();
            var resultEntity = _mapper.Map<FileArchiveModel>(entity);
            result.Add(resultEntity);
        }
        return result;
    }
    public async Task<FileArchiveModel> UpdateFileEntityTypeEntityId(FileEntityTypeEntityId file) {
        var entity  = await _BiUnitOfWork.FileRepository.Find(file.Id);
        entity.FileEntityTypeId = file.FileEntityTypeId;
        entity.EntityId = file.EntityId;
        _BiUnitOfWork.FileRepository.Update(entity);
        await _BiUnitOfWork.Save();
        entity.FileContent = "";
        FileArchiveModel result = _mapper.Map<FileArchiveModel>(entity);
        return result;
    }
    public async Task<List<FileArchiveModel>> GetFileByEntityTypeEntityId(long entityTypeId, long entityId, long userId) { 
        var query = _BiUnitOfWork.FileRepository
            .FindByCondition( x=>x.FileEntityTypeId == entityTypeId );
        if (entityId > 0) {
            query = query.Where(x => x.EntityId == entityId);
        }
        if (userId > 0) {
            query = query.Where(x => x.CreatedUser == userId);
        }
        var result = query.ToList();
        foreach ( var entity in result ){
            entity.FileContent = "";
        }
        return _mapper.Map<List<FileArchiveModel>>(result);
    }
    public async Task<Tuple<List<FileArchiveModel>, long>> GetFileByEntityTypeId(long entityTypeId, int pageNo, int pageCount)
    {
        var query = _BiUnitOfWork.FileRepository
            .FindByCondition(x => x.FileEntityTypeId == entityTypeId);
        var result = query.Skip((pageNo) * pageCount).Take(pageCount).ToList();
        foreach (var entity in result)
        {
            entity.FileContent = "";
        }
        return new Tuple<List<FileArchiveModel>, long>
        (
            _mapper.Map<List<FileArchiveModel>>(
                result)
            ,
            query.Count()
        );
    }

    public async Task<byte[]> GetFile(long id)
    {
        return _mapper.Map<FileArchiveModel>(await _BiUnitOfWork.FileRepository.Find(id)).FileByteContent;
    }
}