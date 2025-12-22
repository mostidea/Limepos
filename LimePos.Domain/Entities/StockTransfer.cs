using System;

namespace LimePos.Domain.Entities
{
    public class StockTransfer
    {
        public Guid Id { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public Guid FromWarehouseId { get; set; }
        public Warehouse FromWarehouse { get; set; }

        public Guid ToWarehouseId { get; set; }
        public Warehouse ToWarehouse { get; set; }

        public Guid Quantity { get; set; }
        public DateTime TransferDate { get; set; } = DateTime.Now;
        public string Description { get; set; }
    }
}
