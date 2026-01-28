using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiveTest_Product_CRUD_Mini_Application.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]

        [StringLength(100)]

        public string Name { get; set; } = null!;

        [Range(0.01, 10000)]

        [Column(TypeName = "decimal(18,2)")]

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
