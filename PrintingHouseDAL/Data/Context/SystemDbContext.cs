using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting;
using PrintingHouseDAL.Entity.Accounting.JournalEntries;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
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
	public class SystemDbContext:IdentityDbContext<ApplicationUser>
	{
		public SystemDbContext(DbContextOptions<SystemDbContext> options):base(options)
		{

		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Call base first to set up Identity tables
			base.OnModelCreating(modelBuilder);

			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            
            modelBuilder.Entity<PurchaseInvoice>()
                .HasOne(x => x.ServiceType)
                .WithMany()
                .HasForeignKey(x => x.ServiceTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Client>()
                .Property(x => x.CommercialRegister)
                .IsRequired(false);
            modelBuilder.Entity<ResponsiblePersonEntity>()
                .HasOne(r => r.Client)
                .WithMany(c => c.ResponsiblePersons)
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ResponsiblePersonEntity>()
                .HasOne(r => r.Vendor)
                .WithMany(v => v.ResponsiblePersons)
                .HasForeignKey(r => r.VendorId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Vendor>()
                .HasOne(x => x.LedgerAccount)
                .WithMany()
                .HasForeignKey(x => x.LedgerAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Client>()
                .HasOne(x => x.LedgerAccount)
                .WithMany()
                .HasForeignKey(x => x.LedgerAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<JournalEntry>()
                .HasMany(x => x.Lines)
                .WithOne(x => x.JournalEntry)
                .HasForeignKey(x => x.JournalEntryId);

            modelBuilder.Entity<JournalEntryLine>()
                .HasOne(x => x.LedgerAccount)
                .WithMany(x => x.JournalEntryLines)
                .HasForeignKey(x => x.LedgerAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<JournalEntryLine>()
                .Property(x => x.Debit)
                .HasPrecision(18, 2);

            modelBuilder.Entity<JournalEntryLine>()
                .Property(x => x.Credit)
                .HasPrecision(18, 2);
            modelBuilder.Entity<SalesPerson>()
                .Property(x => x.CommissionValue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SalesInvoice>()
                .Property(x => x.TotalAmount)
                .HasPrecision(18, 2);
            modelBuilder.Entity<StockTransaction>()
                .Property(x => x.UnitCost)
                .HasPrecision(18, 4);

            modelBuilder.Entity<WorkOrder>()
                .Property(x => x.Quantity)
                .HasPrecision(18, 4);
            modelBuilder.Entity<ReceiptVoucher>()
                .HasOne(x => x.Client)
                .WithMany()
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReceiptVoucher>()
                .HasOne(x => x.CashLedgerAccount)
                .WithMany()
                .HasForeignKey(x => x.CashLedgerAccountId)
                .OnDelete(DeleteBehavior.Restrict);

        }

		public DbSet<Client> Clients { get; set; }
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
        public DbSet<LedgerAccount> LedgerAccounts { get; set; }
        public DbSet<ReceiptVoucher> ReceiptVouchers { get; set; }
        public DbSet<PaymentVoucher> PaymentVouchers { get; set; }
    }
}
