using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSession5.Models
{
    internal class InhertianceDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Company01;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region TPH

            // from child side

            //modelBuilder.Entity<FullTimeEmployee>()
            //    .HasBaseType<Employee>();

            //modelBuilder.Entity<PartTimeEmployee>()
            //    .HasBaseType<Employee>();

            //---------------------------//-----------------//

            // from parent side

            //modelBuilder.Entity<Employee>()
            //    .HasDiscriminator<string>("EmployeeType")
            //    .HasValue<FullTimeEmployee>("FullTime")
            //    .HasValue<PartTimeEmployee>("PartTime");


            #endregion

            #region TPT

            modelBuilder.Entity<FullTimeEmployee>().ToTable("FullTimeEmployees");
            modelBuilder.Entity<PartTimeEmployee>().ToTable("PartTimeEmployees");

            #endregion


        }

        #region TPC
        //public DbSet<Employee> Employees { get; set; } 0
        //public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; } 1
        //public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; } 1
        #endregion

        #region TPH
        //public DbSet<Employee> Employees { get; set; } 1
        //public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; } 0
        //public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; } 0
        #endregion

        #region TPT
        public DbSet<Employee> Employees { get; set; }
        public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
        public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }
        #endregion
    }
}
