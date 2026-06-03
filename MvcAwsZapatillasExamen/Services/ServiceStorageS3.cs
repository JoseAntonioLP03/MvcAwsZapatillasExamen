using Amazon.S3;
using Amazon.S3.Model;
using System.Net;

namespace MvcCoreAWSS3.Services
{
    public class ServiceStorageS3
    {
        private string BucketName;
        private IAmazonS3 clientS3;

        public ServiceStorageS3(IConfiguration configuration, IAmazonS3 clientS3)
        {
            this.BucketName = configuration.GetValue<string>("AWS:BucketName");
            this.clientS3 = clientS3;
        }

        // Si quieres que se guarden en la carpeta 'zapas/', usa este pequeño ajuste:
        public async Task<int> UploadFileAsync(string fileName, Stream stream)
        {
            // Si el nombre del archivo no incluye 'zapas/', se lo añadimos
            string key = fileName.StartsWith("zapas/") ? fileName : "zapas/" + fileName;

            PutObjectRequest request = new PutObjectRequest
            {
                Key = key,
                BucketName = this.BucketName,
                InputStream = stream
            };

            PutObjectResponse response = await this.clientS3.PutObjectAsync(request);

            return (int)response.HttpStatusCode;
        }

        public async Task DeleteFileAsync(string fileName)
        {
            await this.clientS3.DeleteObjectAsync(this.BucketName, fileName);
        }

        public async Task<List<string>> GetFilesAsync()
        {
            ListVersionsResponse response = await this.clientS3.ListVersionsAsync(this.BucketName);
            if (response.Versions == null) return null;

            return response.Versions.Select(x => x.Key).ToList();
        }

        public async Task<Stream> GetPrivateFileAsync(string fileName)
        {
            GetObjectResponse response = await this.clientS3.GetObjectAsync(this.BucketName, fileName);
            return response.ResponseStream;
        }
    }
}