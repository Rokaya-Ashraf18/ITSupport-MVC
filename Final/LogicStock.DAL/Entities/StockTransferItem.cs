using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
    public class StockTransferItem
    {
        public int StockTransferItemId { get; set; }

        public int TransferId { get; set; }
        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        public StockTransfer StockTransfer { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
