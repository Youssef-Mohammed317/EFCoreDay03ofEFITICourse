using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDay03ofEFITICourse
{
    internal class Context: DbContext
    {
        public Context() {
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking; // tracking
        }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<Project> Projects { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Department>().ToTable("Department");
            modelBuilder.Entity<Department>().Property(d => d.Name).IsRequired(true);
            //modelBuilder.Entity<Department>().Property("Name").IsRequired(true);

            // composite primary key
            modelBuilder.Entity<Attendance>().HasKey(a => new { a.EmpID, a.Date });

            modelBuilder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);

            // hidden prop 
            modelBuilder.Entity<Department>()
                .Property<bool>("IsDeleted")
                .IsRequired(true).HasDefaultValue(false);

            // for all entries
            foreach (var model in modelBuilder.Model.GetEntityTypes())
            {
                modelBuilder.Entity(model.Name)
                    .Property<DateTime>("Created_At").IsRequired(true).HasDefaultValue(DateTime.Now);
            }

            base.OnModelCreating(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data source=.;Initial catalog=Intake42Core;integrated security=true;TrustServerCertificate=True;");
            optionsBuilder.LogTo(log => System.Diagnostics.Debug.WriteLine(log));
            #region lazy loading over all app
            //optionsBuilder.UseLazyLoadingProxies(true);
            #endregion
            base.OnConfiguring(optionsBuilder);
        }
    }
}
