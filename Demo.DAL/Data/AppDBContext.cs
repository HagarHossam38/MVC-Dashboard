using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Demo.DAL.Data.Configurations;
using Demo.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace Demo.DAL.Data
{
   public class AppDBContext:/*DbContext*/ IdentityDbContext<ApplicationUser, ApplicationRole,string>
  /*IdentityDbContext<UserClass,RoleClass,Id data type>
   lw mktbtsh 7aga haia5ud el classes btat3t identity */

    {
        //lma 8airna chain constructor mb2nash m7tagen OnConfiguring
        // b2ena n3mlha fi startup.cs => ConfigureServices fn
        public AppDBContext(DbContextOptions<AppDBContext> options):base(options )
        {
            
        }
        
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=AppMVCHH; Trusted_Connection=True");
        //    //base.OnConfiguring(optionsBuilder);
        //}

        // To Apply Configuration in Configuartions classes
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); //lazzzmmm 3shan ys8l bta3t el parent(Parent front api )
            // modelBuilder.ApplyConfiguration(new DepartmentConfigurations()); // n3mlu ll kol class 
            // or
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            // heya lw7dha hatlf 3la kol el classes w tshof men by implement IEntityTypeConfiguration
            // w t3mlu apply
            //---
            //lw 7aben n8ir esm el table
            //modelBuilder.Entity<IdentityRole>().ToTable("Roles");

        }
        public DbSet<Department>Deprartments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        //public DbSet<IdentityUser> Users { get; set; }
        //public DbSet<IdentityRole> Roles { get; set; }
    }
}
