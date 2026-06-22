using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PrintingHouseBLL;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.Services.sales;
using PrintingHouseBLL.Services.Stock;
using PrintingHouseDAL.Data.Context;
using PrintingHouseDAL.Data.Repository;
using PrintingHouseDAL.Data.UnitOfWork;

namespace PrintingHousePL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<SystemDbContext>(options =>

                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );
            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
            builder.Services.AddScoped<IClientService,ClientService>();
            builder.Services.AddScoped<IPurchaseInvoiceService>(sp => ActivatorUtilities.CreateInstance<PurchaseInvoiceService>(sp));
            builder.Services.AddScoped<IVendorService,VendorService>();
            builder.Services.AddScoped<IClientRepository,ClientRepository>();
            builder.Services.AddScoped<IVendorRepository,VendorRepository>();
            builder.Services.AddAutoMapper(X => X.AddProfile<MappingProfile>());
            builder.Services.AddScoped<IWorkorderService, WorkorderService>();
            builder.Services.AddScoped<IStockItemService, StockItemService>();
            builder.Services.AddScoped<IStockTransactionService,StockTransactionService>();
            builder.Services.AddScoped<ISalesInvoiceService,SalesInvoiceService>();
            builder.Services.AddScoped<ISalesPersonService,SalesPersonService>();
            var app = builder.Build();

            // Note: automatic database migration is disabled to avoid PendingModelChanges errors at startup.
            // Please run migrations manually after reviewing changes:
            // dotnet ef migrations add <Name> --project PrintingHouseDAL --startup-project PrintingHousePL
            // dotnet ef database update --project PrintingHouseDAL --startup-project PrintingHousePL

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Client}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
