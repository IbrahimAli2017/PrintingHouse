using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintingHouseDAL.Entity;

namespace PrintingHouseDAL.Data.Configurations
{
    public class InvoiceTypeConfiguration : IEntityTypeConfiguration<InvoiceType>
    {
        public void Configure(EntityTypeBuilder<InvoiceType> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.HasData(

               new InvoiceType
               {
                   Id = 1,
                   Name = "ورق",
                   Description = "فواتير شراء ورق"
               },
               new InvoiceType
               {
                   Id = 2,
                   Name = "خدمة",
                   Description = "خدمات تشغيل (طباعة-سلوفان-تكسير-لزق-زنكات)"
               }


           );
        }
    }
}
