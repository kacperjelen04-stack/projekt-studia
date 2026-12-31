namespace CommerceFlow.Domain;

/// <summary>Encja domenowa. Enkapsulacja: zmiany wyłącznie przez metody z walidacją.</summary>
public sealed class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = "";
    public string Sku { get; private set; } = "";
    public string Category { get; private set; } = "";
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Product() { }

    public static Product Create(string name, string sku, string category, decimal price, int stockQuantity)
    {
        var product = new Product { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
        product.Update(name, sku, category, price, stockQuantity);
        return product;
    }

    public void Update(string name, string sku, string category, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nazwa produktu jest wymagana.");
        if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU jest wymagane.");
        if (string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Kategoria jest wymagana.");
        if (price <= 0) throw new ArgumentException("Cena musi być większa od zera.");
        if (stockQuantity < 0) throw new ArgumentException("Stan magazynowy nie może być ujemny.");

        Name = name.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Category = category.Trim();
        Price = price;
        StockQuantity = stockQuantity;
    }

    public bool IsLowStock => StockQuantity <= 5;
}
