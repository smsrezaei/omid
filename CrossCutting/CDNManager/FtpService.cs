using CDNManager.Config;
using CDNManager.Contract;
using CDNManager.FtpHelper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CDNManager;

public class FtpService : IFtpService
{
    private readonly ILogger<FtpService> _logger;
    private readonly IOptions<FtpConfig> _options;

    public FtpService(ILogger<FtpService> logger, IOptions<FtpConfig> options)
    {
        _logger = logger;
        _options = options;
    }

    public async Task<List<FTPItem>> GetList()
    {
        var ftpClient = new FTPClient(_options.Value.FtpAddress, _options.Value.FtpUser, _options.Value.FtpPass);
        var result = ftpClient.RetrieveDirectoryListingsFromFTP();
        return result;
    }
    public async Task DownloadFile(string ftpFile)
    {
        // Get the object used to communicate with the server.
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_options.Value.FtpAddress + "/" + ftpFile);
        request.Method = WebRequestMethods.Ftp.DownloadFile;

        // This example assumes the FTP site uses anonymous logon.
        request.Credentials = new NetworkCredential(_options.Value.FtpUser, _options.Value.FtpPass);

        FtpWebResponse response = (FtpWebResponse)request.GetResponse();

        Stream responseStream = response.GetResponseStream();
        StreamReader reader = new StreamReader(responseStream);
        //Console.WriteLine(reader.ReadToEnd());
        using (Stream s = File.Create(Environment.CurrentDirectory + "\\" + ftpFile))
        {
            responseStream.CopyTo(s);
        }

        Console.WriteLine($"Download Complete, status {response.StatusDescription}");

        reader.Close();
        response.Close();
    }
    public async Task<string> UploadFile(string ftpFile, string fileContent)
    {
        if (!doesFtpDirectoryExist("/" + _options.Value.ArchiveFtpFolder + "/"))
        {
            createDirectory(_options.Value.ArchiveFtpFolder);
        }

        // Get the object used to communicate with the server.
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_options.Value.FtpAddress + "/" + _options.Value.ArchiveFtpFolder
             +Uri.EscapeDataString(ftpFile));
        request.Method = WebRequestMethods.Ftp.UploadFile;

        request.Credentials = new NetworkCredential(_options.Value.FtpUser, _options.Value.FtpPass);

        //await using FileStream fileStream = File.Open(Environment.CurrentDirectory + "\\" + ftpFile, FileMode.Open, FileAccess.Read);
        //await using Stream requestStream = request.GetRequestStream();
        //await fileStream.CopyToAsync(requestStream);

        var bytes = Convert.FromBase64String(fileContent);
        request.ContentLength = bytes.Length;
        using (Stream s = request.GetRequestStream())
        {
            s.Write(bytes, 0, bytes.Length);
        }
        using FtpWebResponse response = (FtpWebResponse)request.GetResponse();
        Console.WriteLine($"Upload File Complete, status {response.StatusDescription}");
        return _options.Value.FtpAddress + "/" + _options.Value.ArchiveFtpFolder + "/" + ftpFile;
    }
    public async Task<bool> DeleteFileOnFtpServer(string ftpFile)
    {
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_options.Value.FtpAddress + "/" + ftpFile);
        request.Credentials = new NetworkCredential(_options.Value.FtpUser, _options.Value.FtpPass);
        request.Method = WebRequestMethods.Ftp.DeleteFile;

        FtpWebResponse response = (FtpWebResponse)request.GetResponse();
        Console.WriteLine("Delete status: {0}", response.StatusDescription);
        response.Close();
        return true;
    }
    private bool doesFtpDirectoryExist(string dirPath)
    {
        try
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_options.Value.FtpAddress + dirPath);
            request.Method = WebRequestMethods.Ftp.ListDirectory;
            request.Credentials = new NetworkCredential(_options.Value.FtpUser, _options.Value.FtpPass);
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            return true;
        }
        catch (WebException ex)
        {
            return false;
        }
    }
    private bool createDirectory(string directory)
    {
        WebRequest request = (FtpWebRequest)WebRequest.Create(_options.Value.FtpAddress + "/" + directory);
        request.Method = WebRequestMethods.Ftp.MakeDirectory;
        request.Credentials = new NetworkCredential(_options.Value.FtpUser, _options.Value.FtpPass);
        using (var resp = (FtpWebResponse)request.GetResponse())
        {
            Console.WriteLine(resp.StatusCode);
            return true;
        }
    }

}

// https://docs.microsoft.com/en-us/dotnet/framework/network-programming/ftp

//// Get the object used to communicate with the server.
//FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_options.Value.FtpAddress);
//request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

//// This example assumes the FTP site uses anonymous logon.
//request.Credentials = new NetworkCredential(_options.Value.FtpUser, _options.Value.FtpPass);

//FtpWebResponse response = (FtpWebResponse)request.GetResponse();

//Stream responseStream = response.GetResponseStream();
//StreamReader reader = new StreamReader(responseStream);
//Console.WriteLine(reader.ReadToEnd());

//Console.WriteLine($"Directory List Complete, status {response.StatusDescription}");

//reader.Close();
//response.Close();