using System;
using Amazon.S3;

namespace s3cliente;

public interface IS3Service
{
    Task UploadAsync(string bucketName, string key, Stream data);
    Task<Stream> DownloadAsync(string bucketName, string key);
}

public class S3Proxy : IS3Service
{
    private readonly IAmazonS3 _s3Client;
    public S3Proxy(IAmazonS3 s3Client)
    {
        _s3Client = s3Client;
    }

    public async Task UploadAsync(string bucketName, string key, Stream data)
    {
        await _s3Client.PutObjectAsync(new Amazon.S3.Model.PutObjectRequest
        {
            BucketName = bucketName,
            Key = key,
            InputStream = data
        });

        Console.WriteLine($"Uploading file: {key}");
        // Simulate upload logic here
    }

    public async Task<Stream> DownloadAsync(string bucketName, string key)
    {

        var objectResponse = await _s3Client.GetObjectAsync(new Amazon.S3.Model.GetObjectRequest
        {
            BucketName = bucketName,
            Key = key
        });

        return objectResponse.ResponseStream;
    }

}
