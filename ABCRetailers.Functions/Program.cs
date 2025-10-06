using System;
using ABCRetailers.Functions.Helpers;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // ? Connection string (from environment or local dev)
        var storageConnection = Environment.GetEnvironmentVariable("AzureWebJobsStorage")
                                ?? "UseDevelopmentStorage=true";

        // ? Register base Azure service clients
        services.AddSingleton(new TableServiceClient(storageConnection));
        services.AddSingleton(new BlobServiceClient(storageConnection));
        services.AddSingleton(new QueueServiceClient(storageConnection));

        // ? Register helper classes
        services.AddSingleton<HttpJson>();
        services.AddSingleton<MultipartHelper>();
        services.AddSingleton<Map>();
    })
    .Build();

host.Run();
