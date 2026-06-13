using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Data.Configurations
{
	public class PersonConfiguration<T> : IEntityTypeConfiguration<T> where T : OrganizationEntity, new()
	{
		public void Configure(EntityTypeBuilder<T> builder)
		{
			
			builder.Property(X => X.Name).HasColumnType("nvarchar").HasMaxLength(50).IsRequired();
			builder.Property(X => X.CommercialRegister).HasColumnType("nchar(15)").IsRequired();
			builder.ToTable(Tb =>
			{
				Tb.HasCheckConstraint("OnlyNumberConstraint", "CommercialRegister NOT LIKE '%[^0-9]%'");
			});
			builder.OwnsOne(X => X.Address,bA=>
			{
				bA.Property(X => X.Street).HasColumnName("Street").HasColumnType("nvarchar").HasMaxLength(50).IsRequired();
				bA.Property(X => X.City).HasColumnName("City").HasColumnType("nvarchar").HasMaxLength(50).IsRequired();
			}
			);
			builder.Property(X => X.CreatedAt).HasDefaultValueSql("GetDate()");
			builder.HasIndex(X => X.CommercialRegister).IsUnique();


		}
	}
}
