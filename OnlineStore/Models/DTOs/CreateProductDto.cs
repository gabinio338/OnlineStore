using System.ComponentModel.DataAnnotations;

namespace OnlineStoreAPI.Models.DTOs
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Brand { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        public int CategoryId { get; set; }
    }
}