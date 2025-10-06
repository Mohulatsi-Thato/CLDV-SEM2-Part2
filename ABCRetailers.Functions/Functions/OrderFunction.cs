using ABCRetailers.Functions.Entities;
using ABCRetailers.Functions.Helpers;
using ABCRetailers.Functions.Models;
using Azure;
using Azure.Data.Tables;
using Azure.Storage.Queues;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace ABCRetailers.Functions.Functions;

public class OrdersFunctions
{
    private readonly TableClient _tableClient;
    private readonly QueueClient _queueClient;
    private readonly Map _mapper;

    public OrdersFunctions(TableServiceClient tableServiceClient, QueueServiceClient queueServiceClient, Map mapper)
    {
        // ✅ Create or connect to Orders table
        _tableClient = tableServiceClient.GetTableClient("Orders");
        _tableClient.CreateIfNotExists();

        // ✅ Create or connect to Orders queue
        _queueClient = queueServiceClient.GetQueueClient("ordersqueue");
        _queueClient.CreateIfNotExists();

        _mapper = mapper;
    }

    [Function("CreateOrder")]
    public async Task<HttpResponseData> CreateOrder(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "orders")] HttpRequestData req)
    {
        var model = await HttpJson.ReadFromJsonAsync<OrderApiModel>(req.Body);
        if (model == null)
            return req.CreateResponse(System.Net.HttpStatusCode.BadRequest);

        // ✅ Create order entity
        var entity = _mapper.ToEntity(model);
        await _tableClient.AddEntityAsync(entity);

        // ✅ Send message to queue
        var queueMessage = new OrderQueueMessage
        {
            OrderId = entity.RowKey,
            CustomerId = model.CustomerId,
            ProductId = model.ProductId,
            Quantity = model.Quantity,
            TotalAmount = model.TotalAmount
        };

        await _queueClient.SendMessageAsync(JsonSerializer.Serialize(queueMessage));

        return HttpJson.CreateJsonResponse(req, _mapper.ToApiModel(entity), 201);
    }

    [Function("GetOrder")]
    public async Task<HttpResponseData> GetOrder(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "orders/{customerId}/{id}")] HttpRequestData req,
        string customerId, string id)
    {
        try
        {
            var entity = await _tableClient.GetEntityAsync<OrderEntity>($"CUSTOMER_{customerId}", id);
            return HttpJson.CreateJsonResponse(req, _mapper.ToApiModel(entity.Value));
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
        }
    }

    [Function("GetCustomerOrders")]
    public async Task<HttpResponseData> GetCustomerOrders(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "customers/{customerId}/orders")] HttpRequestData req,
        string customerId)
    {
        var orders = _tableClient.Query<OrderEntity>(e => e.PartitionKey == $"CUSTOMER_{customerId}")
            .Select(_mapper.ToApiModel)
            .ToList();

        return HttpJson.CreateJsonResponse(req, orders);
    }
}
