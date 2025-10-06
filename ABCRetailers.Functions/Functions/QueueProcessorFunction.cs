using ABCRetailers.Functions.Models;
using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ABCRetailers.Functions.Functions;

public class QueueProcessorFunctions
{
    private readonly BlobServiceClient _blobServiceClient;

    public QueueProcessorFunctions(BlobServiceClient blobServiceClient)
    {
        _blobServiceClient = blobServiceClient;
    }

    [Function("ProcessOrderQueue")]
    public async Task ProcessOrderQueue(
        [QueueTrigger("orders")] string queueMessage)
    {
        var message = JsonSerializer.Deserialize<OrderQueueMessage>(queueMessage);
        if (message == null) return;

        // Generate invoice content
        var invoiceContent = $@"
            INVOICE
            Order ID: {message.OrderId}
            Customer ID: {message.CustomerId}
            Product ID: {message.ProductId}
            Quantity: {message.Quantity}
            Total Amount: {message.TotalAmount:C}
            Date: {message.Timestamp:yyyy-MM-dd HH:mm:ss}
            
            Thank you for your order!
            ABC Retailers
        ";

        // Save to blob storage
        var blobContainer = _blobServiceClient.GetBlobContainerClient("invoices");
        await blobContainer.CreateIfNotExistsAsync();

        var blobClient = blobContainer.GetBlobClient($"invoice-{message.OrderId}.txt");
        await blobClient.UploadAsync(new MemoryStream(Encoding.UTF8.GetBytes(invoiceContent)), overwrite: true);

        // Here you would also update order status in table storage, send email, etc.
    }
}