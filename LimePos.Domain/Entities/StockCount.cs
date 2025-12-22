namespace LimePos.Domain.Entities
{
    public class StockCount
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal SystemQuantity { get; set; } // Sistemde görünen miktar
        public decimal CountedQuantity { get; set; } // Sayımda çıkan miktar
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 🔸 Fark (Computed Property)
        public decimal Difference => CountedQuantity - SystemQuantity;
    }
}
