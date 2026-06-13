using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintingHouseBLL;
using PrintingHouseBLL.Services;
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
            builder.Services.AddScoped<IVendorService,VendorService>();
            builder.Services.AddScoped<IClientRepository,ClientRepository>();
            builder.Services.AddScoped<IVendorRepository,VendorRepository>();
            builder.Services.AddAutoMapper(X => X.AddProfile<MappingProfile>());

            var app = builder.Build();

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
