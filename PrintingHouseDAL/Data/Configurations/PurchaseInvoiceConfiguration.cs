using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintingHouseDAL.Entity;

namespace PrintingHouseDAL.Data.Configurations
{
    public class PurchaseInvoiceConfiguration : IEntityTypeConfiguration<PurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.InvoiceNumber).IsRequired().HasMaxLength(100);
            builder.HasIndex(x => x.InvoiceNumber).IsUnique();

            builder.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.InvoiceType).WithMany().HasForeignKey(x => x.InvoiceTypeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Items).WithOne(x => x.PurchaseInvoice).HasForeignKey(x => x.PurchaseInvoiceId).OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.TotalAmount).HasColumnType("decimal(18,4)");
        }
    }
}
