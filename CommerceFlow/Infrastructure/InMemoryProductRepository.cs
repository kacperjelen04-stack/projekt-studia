using CommerceFlow.Application;
using CommerceFlow.Domain;

namespace CommerceFlow.Infrastructure;

/// <summary>Repozytorium tylko do demonstracji UI; dane znikną po restarcie/nowej sesji.</summary>
public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products =
    [
        Product.Create("MacBook Air 13 M4", "MBA-13-M4", "Laptopy", 4999.00m, 12),
        Product.Create("Magic Mouse", "MOUSE-01", "Akcesoria", 349.00m, 4),
        Product.Create("Monitor 27 cali 4K", "MON-27-4K", "Monitory", 1599.00m, 8),
        Product.Create("Klawiatura mechaniczna", "KEY-MECH", "Akcesoria", 429.00m, 2),
        Product.Create("Słuchawki bezprzewodowe", "HEAD-BT", "Audio", 699.00m, 19),
        Product.Create("Hub USB-C 7w1", "HUB-USBC", "Akcesoria", 189.00m, 0)
    ];

    public IReadOnlyList<Product> GetAll() => _products.AsReadOnly();
    public Product? GetById(Guid id) => _products.FirstOrDefault(x => x.Id == id);
    public void Add(Product product) => _products.Add(product);
    public void Remove(Guid id) => _products.RemoveAll(x => x.Id == id);
    public bool SkuExists(string sku, Guid? excludingId = null) =>
        _products.Any(x => x.Id != excludingId && x.Sku.Equals(sku.Trim(), StringComparison.OrdinalIgnoreCase));
}
