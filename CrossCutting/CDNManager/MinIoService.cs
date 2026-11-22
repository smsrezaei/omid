using Minio.Exceptions;
using Minio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CDNManager.Contract;
using Microsoft.Extensions.Options;
using CDNManager.Config;
using Minio.DataModel.Args;

namespace CDNManager;

public class MinIoService : IMinIoService
{
    //const string endpoint = "Bifiles.hamrah.academy";
    //const string accessKey = "admin";
    //const string secretKey = "asdpoi123(&*";
    private readonly IOptions<CDNManager.Config.MinioConfig> _options;
    private MinioClient minio;

    public MinIoService(IOptions<CDNManager.Config.MinioConfig> options)
    {
        _options = options;
        minio = (MinioClient?)new MinioClient()
        .WithEndpoint(_options.Value.EndPoint)
        .WithCredentials(_options.Value.AccessKey, _options.Value.SecretKey)
        .WithSSL(true)
        .Build();

        Console.OutputEncoding = Encoding.UTF8;
    }

    public async Task DeleteFileAsync(string name, string ext)
    {
        var bucketName = $"{name.Substring(0, name.IndexOf("-"))}-bucket";
        var objectName = $"{name}.{ext}";

        try
        {
            var args = new RemoveObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName);
            await minio.RemoveObjectAsync(args).ConfigureAwait(false);
            WriteSuccess("Successfully deleted " + objectName);

        }
        catch (MinioException e)
        {
            WriteError($"File Upload Error: {e.Message}");
        }
    }


    public async Task<string> UploadImageAsync(string bucket, string mime, string ext, string name, string base64)
    {
        var bucketName = bucket;
        var objectName = $"{Guid.NewGuid()}{name}"; //.{ext}";
        var base64Image = base64;

        try
        {
            // Check that the bucket exists
            var beArgs = new BucketExistsArgs().WithBucket(bucketName);
            bool found = await minio.BucketExistsAsync(beArgs).ConfigureAwait(false);
            if (!found)
            {
                // Create new bucket
                var mbArgs = new MakeBucketArgs().WithBucket(bucketName);
                await minio.MakeBucketAsync(mbArgs).ConfigureAwait(false);
            }

            // Convert the base64 encoded image data to a byte array
            byte[] imageBytes = Convert.FromBase64String(base64Image);

            // Upload the image
            using (var stream = new MemoryStream(imageBytes))
            {
                var putObjectArgs = new PutObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(objectName)
                    .WithStreamData(stream)
                    .WithObjectSize(stream.Length)
                    .WithContentType(mime);


                await minio.PutObjectAsync(putObjectArgs).ConfigureAwait(false);
            }

            // Generate a pre-signed URL for the uploaded image
            var getObjectArgs = new PresignedGetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName)
            .WithExpiry(604800);

            var url = await minio.PresignedGetObjectAsync(getObjectArgs);
            WriteSuccess("Successfully uploaded " + url);

            return url;

        }
        catch (MinioException e)
        {
            WriteError($"File Upload Error: {e.Message}");
            return null;
        }
    }


    private void WriteSuccess(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(msg);
    }

    private void WriteError(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
    }
}