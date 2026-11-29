using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Entities
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Address { get; set; } = null!;
        public bool IsActive { get; set; }

        public ICollection<Product> Products { get; set; }
            = new List<Product>();

        public ICollection<StockMovement> StockMovements { get; set; }
            = new List<StockMovement>();
    }
}
