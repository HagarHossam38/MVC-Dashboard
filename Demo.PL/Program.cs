using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.BLL;
using Demo.PL.Serivces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Demo.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Demo.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Demo.PL.Helper;

namespace Demo.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            #region Before Upgrading to .net6.0
            //CreateHostBuilder(args).Build().Run();
            #endregion
            #region After Upgrading to .net6.0
            // Difference between .net 6 & .net 5 is .net 6.0 doesnt't have startup file
            // everything will be in the main
            var Builder = WebApplication.CreateBuilder(args);

            #region Configure Services that allow dependency injection

            Builder.Services.AddControllersWithViews();// Register/Add Built in  MVC Services to the container zai DI

            //To Allow Dependency injection 
            //services.AddScoped<AppDBContext>();
            // services.AddDbContext<AppDBContext>();

            //            services.AddDbContext<AppDBContext>(options=> 
            //            {
            //                options.UseSqlServer("Server=.;Database=AppMVCHH; Trusted_Connection=True"); // To open connection
            //            // e7na kona bnft7 connection fi onConfuguring  fn =>(AppDbContext Class)
            //            // bs lw est5dmna override da msh hn7tag onConfuguring
            //});
            //------------------------------------------------
            //               Ways To Allow DI(Dependency Injection)

            // services.AddSingleton
            //services.AddTransient
            //  services.AddScoped<DepartmentRepository>();//Allow DI For DepartmentRepository

            Builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();//Allow DI For DepartmentRepository
            Builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();//Allow DI For DepartmentRepository

            // lma ytlb mnk t-inject object from class that implement IDepartmentRepository inteface 
            // send to it object from DepartmentRepository

            //-----
            Builder.Services.AddDbContext<AppDBContext>(options =>
            {//Register Service Allow DI
                options.UseSqlServer(Builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // 

            #region DependencyInjection
            //3 Method

            // 1.	AddScoped => Lifetime Per Service/Request
            //We use it with AppDbcontext
            //B3d el request object will be unreachable
            Builder.Services.AddScoped<IScopedService, ScopedService>();
            //2.AddTransient => Lifetime Per Operation
            //Used in mapping
            Builder.Services.AddTransient<ITransientService, TransientService>();
            //3.AddSingleton=> Lifetime Per App
            //Used in mapping
            Builder.Services.AddSingleton<ISingletonService, SingletonService>();
            #endregion

            #region Mapper
            // services.AddAutoMapper(typeof(MappingProfiles));
            Builder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfiles()));
            #endregion

            #region UnitOfWork
            Builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion


            #region Security Module
            // bs create object from UserManager/SignInManager by depend on inject objects from 7agat tania kter
            // so we will not use AddScoped
            //services.AddScoped<UserManager<ApplicationUser>>();
            //services.AddScoped<SignInManager<ApplicationUser>>();

            //USE
            //nb3tlha userclass & role class
            Builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<AppDBContext>()
                .AddDefaultTokenProviders();
            #endregion
            Builder.Services.ConfigureApplicationCookie(config => {
                config.LoginPath = "/Account/SignIn";
                config.AccessDeniedPath = "/Account/AccessDenied";

            });
            #endregion

            var app = Builder.Build();
            #region Configture HTTP Pipline or Middlewares


            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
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

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });


            #endregion

            app.Run();
        #endregion
    }

        #region Before Upgrading to .net6.0
        //public static IHostBuilder CreateHostBuilder(string[] args) =>
        //  Host.CreateDefaultBuilder(args)
        //      .ConfigureWebHostDefaults(webBuilder =>
        //      {
        //          webBuilder.UseStartup<Startup>();
        //      }); 
        #endregion
    }
}
