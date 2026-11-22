using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDNManager.Contract;

public interface IMinIoService
{
    public Task<string> UploadImageAsync(string bucket, string mime, string ext, string name, string base64);
    public Task DeleteFileAsync(string name, string ext);
}