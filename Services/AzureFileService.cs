using Azure;
using Azure.Storage.Files.Shares;

namespace WebToFile.Services
{
    public class AzureFileService
    {
        private readonly string _storageAccountName;
        private readonly string _fileShareName;
        private readonly string _storageAccountKey;

        public AzureFileService(string storageAccountName, string fileShareName, string storageAccountKey)
        {
            _storageAccountName = storageAccountName;
            _fileShareName = fileShareName;
            _storageAccountKey = storageAccountKey;
        }

        public async Task UploadFileAsync(string fileName, string content)
        {
            string shareUri = $"https://{_storageAccountName}.file.core.windows.net/{_fileShareName}";
            ShareClient share = new ShareClient(new Uri(shareUri), new Azure.Storage.StorageSharedKeyCredential(_storageAccountName, _storageAccountKey));

            ShareDirectoryClient directory = share.GetRootDirectoryClient();
            ShareFileClient file = directory.GetFileClient(fileName);
            byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(content);

            using (MemoryStream stream = new MemoryStream(byteArray))
            {
                await file.CreateAsync(stream.Length);
                await file.UploadRangeAsync(new HttpRange(0, stream.Length), stream);
            }
        }
    }
}