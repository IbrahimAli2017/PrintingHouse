using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintingHouseDAL.Entity;

namespace PrintingHouseDAL.Data.Configurations
{
    public class ServiceTypeConfiguration : IEntityTypeConfiguration<ServiceType>
    {
        public void Configure(EntityTypeBuilder<ServiceType> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.HasData(

               new ServiceType
               {
                   Id = 1,
                   Name = "طباعة",
                   Description = "خدمات الطباعة"
               },
               new ServiceType
               {
                   Id = 2,
                   Name = "زنكات",
                   Description = "خدمات الزنكات"
               },

               new ServiceType
               {
                   Id = 3,
                   Name = "تصميم",
                   Description = "خدمات التصميم"
               },

               new ServiceType
               {
                   Id = 4,
                   Name = "سلوفان ساخن",
                   Description = "خدمات سلوفان"
               },

               new ServiceType
               {
                   Id = 5,
                   Name = "سلوفان بارد",
                   Description = "خدمات سلوفان (دهبى/فضي)"
               },

               new ServiceType
               {
                   Id = 6,
                   Name = "يوفى",
                   Description = "خدمات يوفى"
               },

               new ServiceType
               {
                   Id = 7,
                   Name = "تكسير",
                   Description = "خدمات تكسير"
               },
               new ServiceType
               {
                   Id = 8,
                   Name = "لزق",
                   Description = "خدمات لزق"
               }

           );
        }
    }
}
