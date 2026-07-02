using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using PrintingHouseBLL;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.Services.Accounting;
using PrintingHouseBLL.Services.ClientStatement;
using PrintingHouseBLL.Services.sales;
using PrintingHouseBLL.Services.Stock;
using PrintingHousePL.Services.Auth;
using PrintingHousePL.Services.Email;
using PrintingHouseDAL.Data.Context;
using PrintingHouseDAL.Data.Repository;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;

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

            // Add Identity services
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<SystemDbContext>()
                .AddDefaultTokenProviders();

            // Configure Identity options
            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
            });

            // Configure authentication cookie
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(24);
                options.SlidingExpiration = true;
            });

            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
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
            builder.Services.AddScoped<IJournalEntryService, JournalEntryService>();
            builder.Services.AddScoped<IReceiptService, ReceiptService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<ILedgerAccountService, LedgerAccountService>();
            builder.Services.AddScoped<IClientStatementService,ClientStatementService>();
            builder.Services.AddScoped<IVendorStatementService,VendorStatementService>();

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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
