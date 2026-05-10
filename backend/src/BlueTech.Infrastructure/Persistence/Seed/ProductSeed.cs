using BlueTech.Domain.Entities;

namespace BlueTech.Infrastructure.Persistence.Seed;

public static class ProductSeed
{
    public static readonly Product[] Data =
    [
        new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "iPhone 15 Pro Max",
            Price = 34_990_000m,
            ImageUrl = "https://picsum.photos/300/200?random=1",
            Description = "Flagship Apple."
        },
        new()
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "MacBook Air M2",
            Price = 26_500_000m,
            ImageUrl = "https://picsum.photos/300/200?random=2",
            Description = "Laptop siêu mỏng."
        },
        new()
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Tai nghe Sony WH-1000XM5",
            Price = 8_490_000m,
            ImageUrl = "https://picsum.photos/300/200?random=3",
            Description = "Chống ồn chủ động."
        },
        new()
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Name = "Đồng hồ Apple Watch S9",
            Price = 10_200_000m,
            ImageUrl = "https://picsum.photos/300/200?random=4",
            Description = "Smartwatch Apple."
        }
    ];
}
