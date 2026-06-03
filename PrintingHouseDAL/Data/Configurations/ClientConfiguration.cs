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
	public class ClientConfiguration : PersonConfiguration<Client>,IEntityTypeConfiguration<Client>
	{
		public new void Configure(EntityTypeBuilder<Client> builder)
		{
			base.Configure(builder);
			builder.Property(X => X.ResponsibleFname).HasColumnType("nvarchar").HasMaxLength(50).IsRequired();
			builder.Property(X => X.ResponsibleLname).HasColumnType("nvarchar").HasMaxLength(50).IsRequired();
			
			
		}
	}
}
