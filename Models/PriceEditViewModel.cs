using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductsValidation.Models
{
    public class PriceEditItem
    {
        public int Id { get; set; }

        // Read-only on the form; always refilled from the data store.
        public string Name { get; set; }

        [Range(0.0, 100000.0, ErrorMessage = "Price must be between 0 and 100000")]
        public decimal Price { get; set; }
    }

    public class PriceEditViewModel
    {
        public Product.Category Type { get; set; }
        public List<PriceEditItem> Items { get; set; } = new List<PriceEditItem>();
    }
}
