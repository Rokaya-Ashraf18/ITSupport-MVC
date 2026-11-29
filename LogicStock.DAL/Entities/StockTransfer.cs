using LogicStock.DAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
    public class StockTransfer
    {
        public int StockTransferId { get; set; }

        public int FromWarehouseId { get; set; }
        public int ToWarehouseId { get; set; }

        public TransferStatus Status { get; set; }

        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public Warehouse FromWarehouse { get; set; } = null!;
        public Warehouse ToWarehouse { get; set; } = null!;

        public ICollection<StockTransferItem> Items { get; set; }
            = new List<StockTransferItem>();

        public ICollection<StockMovement> StockMovements { get; set; }
            = new List<StockMovement>();
    }
}
