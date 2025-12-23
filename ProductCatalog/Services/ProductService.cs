using Microsoft.IdentityModel.Tokens;
using ProductCatalog.Models;
using ProductCatalog.Repositores;

namespace ProductCatalog.Services
{
    public class ProductService: IProductService
    {
        private readonly IproductRepository _repo;
        public ProductService(IproductRepository repo) {
            _repo = repo;
        }

        public IEnumerable<Product> GetProducts(string category, decimal? maxPrice) {
            var query = _repo.GetAll().AsQueryable();
            if(!string.IsNullOrEmpty(category))
                query = query.Where(x => x.Category == category);

            if(maxPrice.HasValue)
                query = query.Where(p=> p.Price == maxPrice);

            return query.ToList();
        }

        public Product GetProduct(int id) => _repo.GetById(id);

        public void Create(Product product)
        {
            _repo.Add(product);
            _repo.Save();
        }

        public void Update(Product product)
        {
            _repo.Update(product);
            _repo.Save();
        }

        public void Delete(int id) {
           var product = _repo.GetById(id);
            if(product != null)
            {
                _repo.Delete(product);
            }
        }
    }
}
