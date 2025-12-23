using ProductCatalog.Models;

namespace ProductCatalog.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetProducts(string category, decimal? maxPrice);
        Product GetProduct(int id);
        void Create(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
