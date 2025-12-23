using ProductCatalog.Models;

namespace ProductCatalog.Repositores
{
    public interface IproductRepository
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(Product product);
        void Save();
    }
}
