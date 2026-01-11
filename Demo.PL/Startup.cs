using Demo.BLL;
using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Data;
using Demo.DAL.Models;
using Demo.PL.Helper;
using Demo.PL.Serivces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace Demo.PL
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; } // Allow Dealing with appdbcontext

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services) // Register
        {
            services.AddControllersWithViews();// Register/Add Built in  MVC Services to the container zai DI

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

            services.AddScoped<IDepartmentRepository,DepartmentRepository>();//Allow DI For DepartmentRepository
            services.AddScoped<IEmployeeRepository,EmployeeRepository>();//Allow DI For DepartmentRepository

            // lma ytlb mnk t-inject object from class that implement IDepartmentRepository inteface 
            // send to it object from DepartmentRepository

            //-----
            services.AddDbContext<AppDBContext>(options =>
           {//Register Service Allow DI
               options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
           });

            // 

            #region DependencyInjection
            //3 Method

            // 1.	AddScoped => Lifetime Per Service/Request
            //We use it with AppDbcontext
            //B3d el request object will be unreachable
            services.AddScoped<IScopedService, ScopedService>();
            //2.AddTransient => Lifetime Per Operation
            //Used in mapping
            services.AddTransient<ITransientService, TransientService>();
            //3.AddSingleton=> Lifetime Per App
            //Used in mapping
            services.AddSingleton<ISingletonService, SingletonService>();
            #endregion

            #region Mapper
           // services.AddAutoMapper(typeof(MappingProfiles));
            services.AddAutoMapper(m=>m.AddProfile(new MappingProfiles()));
            #endregion

            #region UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion


            #region Security Module
            // bs create object from UserManager/SignInManager by depend on inject objects from 7agat tania kter
            // so we will not use AddScoped
            //services.AddScoped<UserManager<ApplicationUser>>();
            //services.AddScoped<SignInManager<ApplicationUser>>();

            //USE
            //nb3tlha userclass & role class
            services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<AppDBContext>()
                .AddDefaultTokenProviders();
            #endregion
            services.ConfigureApplicationCookie(config => {
                config.LoginPath = "/Account/SignIn";
                config.AccessDeniedPath = "/Account/AccessDenied";
               
                } );
		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, IWebHostEnvironment env) //Middleware
        {
            if (env.IsDevelopment())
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
        }
    }
}
