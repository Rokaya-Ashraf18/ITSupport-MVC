using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
    public class StockLevel
    {
        public int StockLevelId { get; set; }

        public int ProductId { get; set; }
        public int WarehouseId { get; set; }

        public decimal Quantity { get; set; }

        public Product Product { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
    }
}
