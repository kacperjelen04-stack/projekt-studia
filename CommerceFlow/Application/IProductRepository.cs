using CommerceFlow.Domain;

namespace CommerceFlow.Application;

/// <summary>Abstrakcja źródła danych. W Etapie 2 podłączymy bazę SQL bez zmiany serwisu.</summary>
public interface IProductRepository
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(Guid id);
    void Add(Product product);
    void Remove(Guid id);
    bool SkuExists(string sku, Guid? excludingId = null);
}
