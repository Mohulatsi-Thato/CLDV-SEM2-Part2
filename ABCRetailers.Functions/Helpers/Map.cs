using ABCRetailers.Functions.Entities;
using ABCRetailers.Functions.Models;
using System;

namespace ABCRetailers.Functions.Helpers;

public class Map
{
    public CustomerEntity ToEntity(CustomerApiModel model)
    {
        return new CustomerEntity
        {
            PartitionKey = "CUSTOMER",
            RowKey = model.Id ?? Guid.NewGuid().ToString(),
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            Phone = model.Phone,
            CreatedAt = DateTime.UtcNow,
            Timestamp = DateTimeOffset.UtcNow
        };
    }

    public CustomerApiModel ToApiModel(CustomerEntity entity)
    {
        return new CustomerApiModel
        {
            Id = entity.RowKey,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email,
            Phone = entity.Phone,
            CreatedAt = entity.CreatedAt
        };
    }

    public ProductEntity ToEntity(ProductApiModel model)
    {
        return new ProductEntity
        {
            PartitionKey = "PRODUCT",
            RowKey = model.Id ?? Guid.NewGuid().ToString(),
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            Category = model.Category,
            CreatedAt = DateTime.UtcNow,
            Timestamp = DateTimeOffset.UtcNow
        };
    }

    public ProductApiModel ToApiModel(ProductEntity entity)
    {
        return new ProductApiModel
        {
            Id = entity.RowKey,
            Name = entity.Name,
            Description = entity.Description,
            Price = entity.Price,
            StockQuantity = entity.StockQuantity,
            Category = entity.Category,
            CreatedAt = entity.CreatedAt
        };
    }

    public OrderEntity ToEntity(OrderApiModel model)
    {
        return new OrderEntity
        {
            PartitionKey = $"CUSTOMER_{model.CustomerId}",
            RowKey = model.Id ?? Guid.NewGuid().ToString(),
            CustomerId = model.CustomerId,
            ProductId = model.ProductId,
            Quantity = model.Quantity,
            TotalAmount = model.TotalAmount,
            Status = model.Status ?? "Pending",
            CreatedAt = DateTime.UtcNow,
            Timestamp = DateTimeOffset.UtcNow
        };
    }

    public OrderApiModel ToApiModel(OrderEntity entity)
    {
        return new OrderApiModel
        {
            Id = entity.RowKey,
            CustomerId = entity.CustomerId,
            ProductId = entity.ProductId,
            Quantity = entity.Quantity,
            TotalAmount = entity.TotalAmount,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt
        };
    }
}