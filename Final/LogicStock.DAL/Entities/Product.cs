using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string SKU { get; set; } = null!;
        public string Name { get; set; } = null!;

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        public string Unit { get; set; } = null!;

        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public decimal MinStockLevel { get; set; }

        public string QRCodeValue { get; set; } = null!;
        public bool IsActive { get; set; }

        public Category Category { get; set; } = null!;
        public Supplier Supplier { get; set; } = null!;

        public ICollection<StockLevel> StockLevels { get; set; }
            = new List<StockLevel>();

        public ICollection<StockMovement> StockMovements { get; set; }
            = new List<StockMovement>();

        public ICollection<StockTransferItem> StockTransferItems { get; set; }
            = new List<StockTransferItem>();

        public ICollection<StockCountItem> StockCountItems { get; set; }
            = new List<StockCountItem>();
    }
}
