namespace BlueTech.Application.Products.Queries.GetProducts;

public sealed record ProductDto(
    Guid Id,
    string Name,
    decimal Price,
    string ImageUrl,
    string Description);
