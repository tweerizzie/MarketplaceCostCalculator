using Application.Models.Products;

namespace Application.Abstractions.Services
{
    public interface IProductService
    {
        /// <summary>
        /// Получить товар по id.
        /// </summary>
        /// <param name="id">Id товара.</param>
        /// <returns></returns>
        Product GetById(int id);

        List<Product> GetProducts(ProductFilter productFilter);

        int CreateProduct(Product product);

        bool UpdateProduct(Product product);

        bool DeleteProduct(int id);
    }
}
