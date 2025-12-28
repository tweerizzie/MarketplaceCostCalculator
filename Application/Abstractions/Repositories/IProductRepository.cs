using Application.Models.Products;

namespace Application.Abstractions.Repositories
{
    public interface IProductRepository
    {
        Product GetById(int id);

        List<Product> GetProducts(ProductFilter productFilter);

        int CreateProduct(Product product);

        bool UpdateProduct(Product product);

        bool DeleteProduct(int id);
    }
}
