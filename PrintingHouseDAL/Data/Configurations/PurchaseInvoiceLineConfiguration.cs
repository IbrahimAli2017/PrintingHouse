using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintingHouseDAL.Entity;

namespace PrintingHouseDAL.Data.Configurations
{
    public class PurchaseInvoiceLineConfiguration : IEntityTypeConfiguration<PurchaseInvoiceLine>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoiceLine> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Quantity).HasColumnType("decimal(18,4)").IsRequired();
            builder.Property(x => x.UnitPrice).HasColumnType("decimal(18,4)").IsRequired();
            builder.Property(x => x.LineTotal).HasColumnType("decimal(18,4)").IsRequired();
            builder.Property(x => x.Width).HasColumnType("decimal(18,4)");
            builder.Property(x => x.Height).HasColumnType("decimal(18,4)");
            builder.Property(x => x.GSM).HasColumnType("decimal(18,4)");

            builder.HasOne(x => x.ServiceType).WithMany().HasForeignKey(x => x.ServiceTypeId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
