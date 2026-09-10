using Azure;
using Azure.Storage.Files.Shares;
namespace WebToFile.Services;
public class AzureFileService
{
    private readonly IConfiguration configuration;
    public AzureFileService(IConfiguration configuration) { this.configuration = configuration; }
    public async Task UploadFileAsync(string fileName, string content)
    {
        var share = new ShareClient(StorageSettings.Require(configuration, "ConnectionString"), StorageSettings.Require(configuration, "FileShareName"));
        await share.CreateIfNotExistsAsync();
        var file = share.GetRootDirectoryClient().GetFileClient(Path.GetFileName(fileName));
        var bytes = System.Text.Encoding.UTF8.GetBytes(content);
        using var stream = new MemoryStream(bytes);
        await file.CreateAsync(stream.Length);
        await file.UploadRangeAsync(new HttpRange(0, stream.Length), stream);
    }
}
