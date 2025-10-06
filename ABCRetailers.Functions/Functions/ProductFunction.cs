using ABCRetailers.Functions.Entities;
using ABCRetailers.Functions.Helpers;
using ABCRetailers.Functions.Models;
using Azure;
using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Linq;
using System.Threading.Tasks;

namespace ABCRetailers.Functions.Functions;

public class ProductsFunctions
{
    private readonly TableClient _productsTable;
    private readonly Map _mapper;

    public ProductsFunctions(TableServiceClient tableServiceClient, Map mapper)
    {
        // ✅ Create or connect to Products table
        _productsTable = tableServiceClient.GetTableClient("Products");
        _productsTable.CreateIfNotExists();

        _mapper = mapper;
    }

    [Function("CreateProduct")]
    public async Task<HttpResponseData> CreateProduct(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "products")] HttpRequestData req)
    {
        var model = await HttpJson.ReadFromJsonAsync<ProductApiModel>(req.Body);
        if (model == null)
            return req.CreateResponse(System.Net.HttpStatusCode.BadRequest);

        var entity = _mapper.ToEntity(model);
        await _productsTable.AddEntityAsync(entity);

        return HttpJson.CreateJsonResponse(req, _mapper.ToApiModel(entity), 201);
    }

    [Function("GetProduct")]
    public async Task<HttpResponseData> GetProduct(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "products/{id}")] HttpRequestData req,
        string id)
    {
        try
        {
            var entity = await _productsTable.GetEntityAsync<ProductEntity>("PRODUCT", id);
            return HttpJson.CreateJsonResponse(req, _mapper.ToApiModel(entity.Value));
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
        }
    }

    [Function("GetAllProducts")]
    public async Task<HttpResponseData> GetAllProducts(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "products")] HttpRequestData req)
    {
        var products = _productsTable.Query<ProductEntity>(e => e.PartitionKey == "PRODUCT")
            .Select(_mapper.ToApiModel)
            .ToList();

        return HttpJson.CreateJsonResponse(req, products);
    }
}
