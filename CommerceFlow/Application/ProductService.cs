using CommerceFlow.Domain;

namespace CommerceFlow.Application;

/// <summary>Logika aplikacji, niezależna od Blazora i konkretnej bazy danych.</summary>
public sealed class ProductService(IProductRepository repository)
{
    public IReadOnlyList<Product> All() => repository.GetAll().OrderBy(x => x.Name).ToList();
    public Product? Find(Guid id) => repository.GetById(id);

    public void Create(string name, string sku, string category, decimal price, int stock)
    {
        if (repository.SkuExists(sku)) throw new ArgumentException("Produkt z takim SKU już istnieje.");
        repository.Add(Product.Create(name, sku, category, price, stock));
    }

    public void Update(Guid id, string name, string sku, string category, decimal price, int stock)
    {
        var product = repository.GetById(id) ?? throw new InvalidOperationException("Nie znaleziono produktu.");
        if (repository.SkuExists(sku, id)) throw new ArgumentException("Produkt z takim SKU już istnieje.");
        product.Update(name, sku, category, price, stock);
    }

    public void Delete(Guid id)
    {
        if (repository.GetById(id) is null) throw new InvalidOperationException("Nie znaleziono produktu.");
        repository.Remove(id);
    }
}
