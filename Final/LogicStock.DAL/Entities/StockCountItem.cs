using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
    public class StockCountItem
    {
        public int StockCountItemId { get; set; }

        public int CountId { get; set; }
        public int ProductId { get; set; }

        public decimal SystemQty { get; set; }
        public decimal CountedQty { get; set; }
        public decimal Difference { get; set; }

        public StockCount StockCount { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
