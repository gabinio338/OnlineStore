using System.ComponentModel.DataAnnotations;

namespace OnlineStoreAPI.Models.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Brand { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public int Stock { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}