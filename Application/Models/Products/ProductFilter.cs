namespace Application.Models.Products
{
    public class ProductFilter
    {
        /// <summary>
        /// Идентификатор.
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// Идентификаторы.
        /// </summary>
        public int[]? Ids {  get; set; }

        /// <summary>
        /// Артикул.
        /// </summary>
        public string? Article { get; set; }

        /// <summary>
        /// Наименование.
        /// </summary>
        public string? Name { get; set; }

    }
}
