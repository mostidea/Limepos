using System.Collections.Generic;

namespace LimePos.Domain.Entities
{
    public class Warehouse
    {
        public Guid Id { get; set; }

        // 📦 Depo Adı
        public string Name { get; set; }

        // 📍 Konum (isteğe bağlı)
        public string Location { get; set; }

        // 🧾 Açıklama
        public string Description { get; set; }

        // 🔗 Ürün ilişkisi (isteğe bağlı)
        public ICollection<Product> Products { get; set; }
    }
}
