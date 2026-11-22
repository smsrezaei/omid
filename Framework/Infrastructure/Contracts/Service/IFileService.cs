using Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface IFileService
{
    public Task<FileArchiveModel> GetFileById(long id);
    public Task<FileArchiveModel> GetFileByIdWithContent(long id);
    public Task<List<FileArchiveModel>> UploadFiles(List<FileArchiveModel> FilesToUpload);
    public Task<FileArchiveModel> Create(FileArchiveModel model);
    public Task<FileArchiveModel> UpdateFileEntityTypeEntityId(FileEntityTypeEntityId file);
    public Task<List<FileArchiveModel>> GetFileByEntityTypeEntityId(long entityTypeId, long entityId, long userId);
    public Task<Tuple<List<FileArchiveModel>, long>> GetFileByEntityTypeId(long entityTypeId, int pageNo, int pageCount);
    public Task<byte[]> GetFile(long id);
}