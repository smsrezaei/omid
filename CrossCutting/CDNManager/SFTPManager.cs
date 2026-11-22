using CDNManager.Config;
using CDNManager.Contract;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Renci.SshNet;
using System.Diagnostics;

namespace CDNManager;

public class SFTPManager : ISFTPManager
{
    private readonly ILogger<FtpService> _logger;
    private readonly IOptions<FtpConfig> _options;

    public SFTPManager(ILogger<FtpService> logger, IOptions<FtpConfig> options)
    {
        _logger = logger;
        _options = options;
    }

    public async Task<string> UploadFile(string ftpFile, string fileContent)
    {
        using (var client = new SftpClient(_options.Value.FtpAddress, _options.Value.FtpPort, _options.Value.FtpUser, _options.Value.FtpPass))
        {
            client.Connect();
            if (client.IsConnected)
            {
                Debug.WriteLine("I'm connected to the client");

                var bytes = Convert.FromBase64String(fileContent);
                var stream = new MemoryStream(bytes);
                client.UploadFile(stream, "/" + _options.Value.ArchiveFtpFolder + "/" + ftpFile);
                return _options.Value.FtpAddress + "/" + _options.Value.ArchiveFtpFolder + "/" + ftpFile;
            }
            else
            {
                Debug.WriteLine("I couldn't connect");
                return null; 
            }
            return null;
        }
    }

    public void FileUploadSFTP()
    {
        var host = "whateverthehostis.com";
        var port = 22;
        var username = "username";
        var password = "passw0rd";

        // http://stackoverflow.com/questions/18757097/writing-data-into-csv-file/39535867#39535867
        byte[] csvFile = null; // DownloadCSV(); // Function returns byte[] csv file

        using (var client = new SftpClient(host, port, username, password))
        {
            client.Connect();
            if (client.IsConnected)
            {
                Debug.WriteLine("I'm connected to the client");

                using (var ms = new MemoryStream(csvFile))
                {
                    client.BufferSize = (uint)ms.Length; // bypass Payload error large files
                    client.UploadFile(ms, null);
                }
            }
            else
            {
                Debug.WriteLine("I couldn't connect");
            }
        }
    }
    public void FileUploadSFTP2()
    {
        var host = "whateverthehostis.com";
        var port = 22;
        var username = "username";
        var password = "passw0rd";

        // path for file you want to upload
        var uploadFile = @"c:yourfilegoeshere.txt";

        using (var client = new SftpClient(host, port, username, password))
        {
            client.Connect();
            if (client.IsConnected)
            {
                Debug.WriteLine("I'm connected to the client");

                using (var fileStream = new FileStream(uploadFile, FileMode.Open))
                {

                    client.BufferSize = 4 * 1024; // bypass Payload error large files
                    client.UploadFile(fileStream, Path.GetFileName(uploadFile));
                }
            }
            else
            {
                Debug.WriteLine("I couldn't connect");
            }
        }
    }
}
//https://stackoverflow.com/questions/26700765/c-sharp-sftp-upload-files
//https://www.c-sharpcorner.com/blogs/sftp-file-upload-with-c-sharp-application
//https://stackoverflow.com/questions/45945512/upload-data-from-memory-to-sftp-server-using-ssh-net