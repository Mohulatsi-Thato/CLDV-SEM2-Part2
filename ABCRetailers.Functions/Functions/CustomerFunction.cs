using System;
using System.Linq;
using System.Threading.Tasks;
using ABCRetailers.Functions.Entities;
using ABCRetailers.Functions.Helpers;
using ABCRetailers.Functions.Models;
using Azure;
using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace ABCRetailers.Functions.Functions
{
    public class CustomersFunctions
    {
        private readonly TableClient _customersTable;
        private readonly Map _mapper;

        public CustomersFunctions(TableServiceClient tableServiceClient, Map mapper)
        {
            // ✅ Create or connect to Customers table
            _customersTable = tableServiceClient.GetTableClient("Customers");
            _customersTable.CreateIfNotExists();

            _mapper = mapper;
        }

        [Function("CreateCustomer")]
        public async Task<HttpResponseData> CreateCustomer(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "customers")] HttpRequestData req)
        {
            var model = await HttpJson.ReadFromJsonAsync<CustomerApiModel>(req.Body);
            if (model == null)
                return req.CreateResponse(System.Net.HttpStatusCode.BadRequest);

            var entity = _mapper.ToEntity(model);
            await _customersTable.AddEntityAsync(entity);

            return HttpJson.CreateJsonResponse(req, _mapper.ToApiModel(entity), 201);
        }

        [Function("GetAllCustomers")]
        public async Task<HttpResponseData> GetAllCustomers(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "customers")] HttpRequestData req)
        {
            var customers = _customersTable.Query<CustomerEntity>(e => e.PartitionKey == "CUSTOMER")
                .Select(_mapper.ToApiModel)
                .ToList();

            return HttpJson.CreateJsonResponse(req, customers);
        }

        [Function("GetCustomer")]
        public async Task<HttpResponseData> GetCustomer(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "customers/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                var entity = await _customersTable.GetEntityAsync<CustomerEntity>("CUSTOMER", id);
                return HttpJson.CreateJsonResponse(req, _mapper.ToApiModel(entity.Value));
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
            }
        }
    }
}
