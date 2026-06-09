using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Data.Configurations
{
	public class ClientPhonesConfiguration : IEntityTypeConfiguration<ClientPhoneNumbers>
	{
		public void Configure(EntityTypeBuilder<ClientPhoneNumbers> builder)
		{
			builder.Property(X => X.PhoneNumber).HasColumnType("nchar(11)").IsRequired();
			builder.ToTable(Tb =>Tb.HasCheckConstraint("PhoneFormatConstraint", "PhoneNumber Like '01%' and PhoneNumber Not Like '%[^0-9]%'"));
			builder.Ignore(X => X.Id);
			builder.HasKey(X => new { X.PhoneNumber, X.ClientId });
			builder.HasOne(X=>X.Client).WithMany(X=>X.ClientPhoneNumbers).HasForeignKey(X=>X.ClientId);
			builder.Property(X => X.CreatedAt).HasDefaultValueSql("GetDate()");
			builder.HasIndex(X => X.PhoneNumber).IsUnique();
			builder.Ignore(X => X.UpdatedAt);
		}
	}
}
