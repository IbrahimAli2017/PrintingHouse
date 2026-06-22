using Microsoft.EntityFrameworkCore;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Sales;
using PrintingHouseDAL.Entity.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Data.Context
{
	public class SystemDbContext:DbContext
	{
		public SystemDbContext(DbContextOptions<SystemDbContext> options):base(options)
		{
			
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
		}

		public DbSet<Client> Clients { get; set; }
		public DbSet<ClientPhoneNumbers> ClientPhones { get; set; }
		public DbSet<Vendor> Vendors { get; set; }
		public DbSet<VendorPhoneNumbers> VendorPhones { get; set; }
		public DbSet<ResponsiblePersonEntity> ResponsiblePersons { get; set; }
		public DbSet<InvoiceType> InvoiceTypes { get; set; }
		public DbSet<ServiceType> ServiceTypes { get; set; }
		public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
		public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }
		public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<StockItem> StockItems { get; set; }

        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<SalesPerson> SalesPersons { get; set; }
    }
}
