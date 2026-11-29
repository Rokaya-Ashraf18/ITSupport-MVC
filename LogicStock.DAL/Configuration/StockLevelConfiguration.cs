using LogicStock.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogicStock.DAL.Configuration
{
    public class StockLevelConfiguration
     : IEntityTypeConfiguration<StockLevel>
    {
        public void Configure(EntityTypeBuilder<StockLevel> builder)
        {
            builder.HasKey(s => s.StockLevelId);

            builder.Property(s => s.Quantity)
                .HasPrecision(18, 2);

            builder.HasOne(s => s.Product)
                .WithMany(p => p.StockLevels)
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Warehouse)
                .WithMany(w => w.StockLevels)
                .HasForeignKey(s => s.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => new
            {
                s.ProductId,
                s.WarehouseId
            }).IsUnique();
        }
    }
}
