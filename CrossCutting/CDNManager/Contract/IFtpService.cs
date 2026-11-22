using CDNManager.FtpHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDNManager.Contract;

public interface IFtpService
{
    public Task<List<FTPItem>> GetList();
    public Task DownloadFile(string ftpFile);
    public Task<string> UploadFile(string ftpFile, string fileContent);
    public Task<bool> DeleteFileOnFtpServer(string ftpFile);
}
