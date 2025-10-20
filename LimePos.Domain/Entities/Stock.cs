using System;
using LimePos.Domain.Entities;

namespace LimePos.Domain.Entities
{
    public class Stock
    {
        public int Id { get; set; }

        // 🔗 Ürün ile ilişki
        public int ProductId { get; set; }
        public Product Product { get; set; }

        // 📦 Stok miktarı
        public decimal Quantity { get; set; }

        // 📍 Hangi depoda tutuluyor (gereksinim dosyasında “Depolar” başlığı geçiyor)
        public string Warehouse { get; set; }

        // 📅 İşlem tarihi (giriş / çıkış / sayım farkı)
        public DateTime Date { get; set; } = DateTime.Now;

        // ⚙️ İşlem türü (örnek: Giriş, Çıkış, Sayım, Transfer)
        public string TransactionType { get; set; }

        // 🧾 Açıklama (örnek: "Sayım farkı", "Tedarikçi alımı", "Satış çıkışı")
        public string Description { get; set; }

        // 🔔 Minimum stok (azalan ürün kontrolü için)
        public decimal MinStock { get; set; } = 10;
    }
}
