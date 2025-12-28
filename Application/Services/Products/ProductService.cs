using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.Models.Products;

namespace Application.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public int CreateProduct(Product product)
        {
            return _productRepository.CreateProduct(product);
        }

        public bool DeleteProduct(int id)
        {
            throw new NotImplementedException();
        }

        public Product GetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetProducts(ProductFilter productFilter)
        {
            throw new NotImplementedException();
        }

        public bool UpdateProduct(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
