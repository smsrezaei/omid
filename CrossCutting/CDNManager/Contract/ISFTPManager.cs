using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDNManager.Contract;

public interface ISFTPManager
{
    public Task<string> UploadFile(string ftpFile, string fileContent);
}
