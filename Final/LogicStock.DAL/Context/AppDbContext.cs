
using LogicStock.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LogicStock.DAL.Context
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<DbContext> options)
             : base(options)
        {
        }

        public DbSet<Warehouse> Warehouses ;
        public DbSet<Supplier> Suppliers ;
        public DbSet<Category> Categories;
        public DbSet<Product> Products ;
        public DbSet<StockLevel> StockLevels ;
        public DbSet<StockMovement> StockMovements ;
        public DbSet<StockTransfer> StockTransfers;
        public DbSet<StockTransferItem> StockTransferItems;
        public DbSet<StockCount> StockCounts ;
        public DbSet<StockCountItem> StockCountItems;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(DbContext).Assembly);
        }
    }
}
