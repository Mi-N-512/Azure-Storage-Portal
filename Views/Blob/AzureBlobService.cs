using Azure.Storage.Blobs;
namespace Project_CLDV6212_POE.Views.Blob;
public class AzureBlobService
{
    private readonly IConfiguration configuration;
    public AzureBlobService(IConfiguration configuration) { this.configuration = configuration; }
    public async Task<string> UploadFileAsync(IFormFile file)
    {
        var client = new BlobServiceClient(StorageSettings.Require(configuration, "ConnectionString"));
        var container = client.GetBlobContainerClient(StorageSettings.Require(configuration, "BlobContainerName"));
        await container.CreateIfNotExistsAsync(Azure.Storage.Blobs.Models.PublicAccessType.None);
        var blob = container.GetBlobClient(Path.GetFileName(file.FileName));
        await using var stream = file.OpenReadStream();
        await blob.UploadAsync(stream, overwrite: true);
        return blob.Uri.ToString();
    }
}
