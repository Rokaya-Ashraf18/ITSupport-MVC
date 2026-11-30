using LogicStock.DAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
    public class StockMovement
    {
        public int StockMovementId { get; set; }

        public int ProductId { get; set; }
        public int WarehouseId { get; set; }

        public MovementType MovementType { get; set; }

        public decimal Quantity { get; set; }

        public string ReferenceNo { get; set; } = null!;

        public int? SupplierId { get; set; }
        public int? TransferId { get; set; }

        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public string? Notes { get; set; }

        public Product Product { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;

        public Supplier? Supplier { get; set; }
        public StockTransfer? StockTransfer { get; set; }
    }
}
