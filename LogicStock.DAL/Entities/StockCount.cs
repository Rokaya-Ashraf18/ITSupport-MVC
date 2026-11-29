using LogicStock.DAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
    public class StockCount
    {
        public int StockCountId { get; set; }

        public int WarehouseId { get; set; }

        public DateTime CountDate { get; set; }

        public CountType CountType { get; set; }
        public CountStatus Status { get; set; }

        public string CreatedBy { get; set; } = null!;

        public Warehouse Warehouse { get; set; } = null!;

        public ICollection<StockCountItem> Items { get; set; }
            = new List<StockCountItem>();
    }
}
