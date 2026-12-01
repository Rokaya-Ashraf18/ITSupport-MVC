using LogicStock.BLL.DTOs.BoundVM;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.DAL.Entities;
using LogicStock.DAL.Repositories.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Implementation
{
    public class InBoundService : IInBoundSrvice
    {
        private readonly IRepository<StockMovement> repo;

        public InBoundService(IRepository<StockMovement> repo)
        {
            this.repo = repo;
        }

        public Task<IEnumerable<InBoundDTO>> GetAllInboundsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<InBoundDTO?> GetInboundByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ReceiveStockAsync(InBoundDTO inbound)
        {
            
            
        }

        public async Task<List<string>>? ValidateAsync(InBoundDTO dto)
        {
            var errors = new List<string>();

            if (await repo.GetByIdAsync(dto.Supplier.SupplierId) is null)
                errors.Add("Supplier Not Exist");

            if (await repo.GetByIdAsync(dto.Product.ProductId) is null)
                errors.Add("Product Not Exist");

            if (await repo.GetByIdAsync(dto.Warehouse.WarehouseId) is null)
                errors.Add("Warehouse Not Exist");
            return errors;
        }
    }
}
