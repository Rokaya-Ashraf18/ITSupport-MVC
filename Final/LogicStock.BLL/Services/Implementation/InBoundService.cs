using LogicStock.BLL.DTOs.BoundVM;
using LogicStock.BLL.Services.Abstraction;
using LogicStock.DAL.Entities;
using LogicStock.DAL.Entities.Enums;
using LogicStock.DAL.Repositories.Abstraction;

namespace LogicStock.BLL.Services.Implementation
{
    public class InBoundService : IInBoundSrvice
    {
        private readonly IRepository<StockMovement> movmentepo;
        private readonly IRepository<StockLevel> levelRepo;
        private readonly IStockLevelRepo levelRepoSpecial;
        private readonly IRepository<Supplier> supplierRepo;
        private readonly IRepository<Product> productRepo;
        private readonly IRepository<Warehouse> warehouseRepo;

        public InBoundService(IRepository<StockMovement> movmentepo, IRepository<StockLevel> levelRepo, IStockLevelRepo levelRepoSpecial, IRepository<Supplier> supplierRepo, IRepository<Product> productRepo, IRepository<Warehouse> warehouseRepo)
        {
            this.movmentepo = movmentepo;
            this.levelRepo = levelRepo;
            this.levelRepoSpecial = levelRepoSpecial;
            this.supplierRepo = supplierRepo;
            this.productRepo = productRepo;
            this.warehouseRepo = warehouseRepo;
        }

      

        public async Task<bool> ReceiveStockAsync(InBoundDTO inbound)
        {
            if (inbound is not null)
            {
                var errors = await ValidateAsync(inbound);

              
                    if (errors.Count == 0)
                    {
                    var stocklevel = await levelRepoSpecial.GetStockLevelByWharehouseAndProduct(inbound.Warehouse.WarehouseId, inbound.Product.ProductId);
                    if (stocklevel is not null)
                    {
                        var newStockLevel = stocklevel;
                        newStockLevel.Quantity += inbound.Quantity;
                        await levelRepo.Update(stocklevel.StockLevelId, newStockLevel);

                    }
                    else
                    {
                        var newStockLevel = new StockLevel
                        {
                            ProductId = inbound.Product.ProductId,
                            WarehouseId = inbound.Warehouse.WarehouseId,
                            Quantity = inbound.Quantity
                        };

                        await levelRepo.AddAsync(newStockLevel);
                    }
                    StockMovement stockMovement = new StockMovement()
                    {
                        ProductId = inbound.Product.ProductId,
                        Product = inbound.Product,
                        Supplier = inbound.Supplier,
                        Warehouse = inbound.Warehouse,
                        WarehouseId = inbound.Warehouse.WarehouseId,
                        MovementType = MovementType.Inbound,
                        Quantity = inbound.Quantity,
                        ReferenceNo = inbound.ReferenceNo,
                        Notes = inbound.Notes,
                        CreatedAt = DateTime.Now
                    };
                    await movmentepo.AddAsync(stockMovement);
                    await movmentepo.SaveAsync();

                    return true;
                }
            }
            return false;
        }

        public async Task<List<string>> ValidateAsync(InBoundDTO dto)
        {
            var errors = new List<string>();
            if(dto.Quantity<=0)
                errors.Add("Quantity Must Be Greater Than Zero");
            if (await supplierRepo.GetByIdAsync(dto.Supplier.SupplierId) is null)
                errors.Add("Supplier Not Exist");

            if (await productRepo.GetByIdAsync(dto.Product.ProductId) is null)
                errors.Add("Product Not Exist");

            if (await warehouseRepo.GetByIdAsync(dto.Warehouse.WarehouseId) is null)
                errors.Add("Warehouse Not Exist");
            return errors;
        }
    }
}
