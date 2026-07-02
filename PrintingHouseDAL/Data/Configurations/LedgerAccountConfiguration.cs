using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;

namespace PrintingHouseDAL.Data.Configurations
{
    public class LedgerAccountConfiguration : IEntityTypeConfiguration<LedgerAccount>
    {
        public void Configure(EntityTypeBuilder<LedgerAccount> builder)
        {
            builder.HasData(
                new LedgerAccount
                {
                    Id = 1,
                    AccountCode = "1000",
                    AccountName = "الخزينة الرئيسية",
                    AccountType = AccountType.Cash,
                    IsActive = true
                },
                new LedgerAccount
                {
                    Id = 2,
                    AccountCode = "1001",
                    AccountName = "البنك الاهلى القطرى",
                    AccountType = AccountType.Bank,
                    IsActive = true
                },

                new LedgerAccount
                {
                    Id = 3,
                    AccountCode = "1002",
                    AccountName = "البنك الاهلى المصري",
                    AccountType = AccountType.Bank,
                    IsActive = true
                },
                new LedgerAccount
                {
                    Id = 4,
                    AccountCode = "1100",
                    AccountName = "Accounts Receivable",
                    AccountType = AccountType.Asset,
                    IsActive = true
                },
                new LedgerAccount
                {
                    Id = 5,
                    AccountCode = "4000",
                    AccountName = "Sales Revenue",
                    AccountType = AccountType.Revenue,
                    IsActive = true
                }
            );
        }
    }
}