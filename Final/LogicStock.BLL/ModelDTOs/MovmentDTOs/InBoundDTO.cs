using LogicStock.DAL.Entities;

namespace LogicStock.BLL.DTOs.BoundVM
{
    public class InBoundDTO
    {
        public Product Product { get; set; }
        public Supplier Supplier { get; set; }
        public Warehouse Warehouse { get; set; }
        public decimal Quantity { get; set; }
        public string ReferenceNo { get; set; } = null!;
        public string? Notes { get; set; }
    }
}
