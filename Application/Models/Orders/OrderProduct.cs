using Application.Models.Products;

namespace Application.Models.Orders
{
    public class OrderProduct
    {
        /// <summary>
        /// Идентификатор.
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// Индентификатор заказа.
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// Индентификатор товара.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Количество товара.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Товар.
        /// </summary>
        public Product? Product { get; set; }

        /// <summary>
        /// Заказ.
        /// </summary>
        public Order? Order { get; set; }

    }
}
