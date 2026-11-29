using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
   
        public class Warehouse
        {
            public int WarehouseId { get; set; }
            public string Code { get; set; } = null!;
            public string Name { get; set; } = null!;
            public string Location { get; set; } = null!;
            public string ManagerName { get; set; } = null!;
            public bool IsActive { get; set; }

            public ICollection<StockLevel> StockLevels { get; set; }
                = new List<StockLevel>();

            public ICollection<StockMovement> StockMovements { get; set; }
                = new List<StockMovement>();

            public ICollection<StockCount> StockCounts { get; set; }
                = new List<StockCount>();

            public ICollection<StockTransfer> OutgoingTransfers { get; set; }
                = new List<StockTransfer>();

            public ICollection<StockTransfer> IncomingTransfers { get; set; }
                = new List<StockTransfer>();
        }
    }

