using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ABCRetailers.Functions.Functions;

public class BlobFunctions
{
    private readonly BlobServiceClient _blobServiceClient;

    public BlobFunctions(BlobServiceClient blobServiceClient)
    {
        _blobServiceClient = blobServiceClient;
    }

    [Function("GetInvoice")]
    public async Task<HttpResponseData> GetInvoice(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "invoices/{orderId}")] HttpRequestData req,
        string orderId)
    {
        try
        {
            var blobContainer = _blobServiceClient.GetBlobContainerClient("invoices");
            var blobClient = blobContainer.GetBlobClient($"invoice-{orderId}.txt");

            if (!await blobClient.ExistsAsync())
                return req.CreateResponse(System.Net.HttpStatusCode.NotFound);

            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "text/plain");

            var downloadInfo = await blobClient.DownloadAsync();
            await downloadInfo.Value.Content.CopyToAsync(response.Body);

            return response;
        }
        catch
        {
            return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
        }
    }
}