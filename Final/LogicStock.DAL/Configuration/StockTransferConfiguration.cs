using LogicStock.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogicStock.DAL.Configuration
{
    public class StockTransferConfiguration
    : IEntityTypeConfiguration<StockTransfer>
    {
        public void Configure(EntityTypeBuilder<StockTransfer> builder)
        {
            builder.HasKey(t => t.StockTransferId);

            builder.Property(t => t.Status)
                .HasConversion<string>();

            builder.HasOne(t => t.FromWarehouse)
                .WithMany(w => w.OutgoingTransfers)
                .HasForeignKey(t => t.FromWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.ToWarehouse)
                .WithMany(w => w.IncomingTransfers)
                .HasForeignKey(t => t.ToWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
