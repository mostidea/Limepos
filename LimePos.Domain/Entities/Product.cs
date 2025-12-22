using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LimePos.Domain.Entities
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Category { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalePrice { get; set; }

        public int StockQuantity { get; set; }

        [StringLength(100)]
        public string Unit { get; set; }
        public int MinStock { get; set; } = 10; // Varsayılan minimum stok eşiği
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
