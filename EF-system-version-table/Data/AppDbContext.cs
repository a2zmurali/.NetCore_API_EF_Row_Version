using EmployeeVersionedEFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EmployeeVersionedEFCore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Test> Test { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);

                // RowVersion for concurrency
                entity.Property(e => e.RowVersion)
                      .IsRowVersion()
                      .IsConcurrencyToken();

              
                entity.ToTable(
                "Employees",
                buildAction =>
                {
                    buildAction.IsTemporal();
                    buildAction.Property<DateTime>("PeriodStart").HasColumnName("PeriodStart");
                    buildAction.Property<DateTime>("PeriodEnd").HasColumnName("PeriodEnd");
                });


                entity.OwnsOne(x => x.Address, buildAction =>
                {
                    buildAction.ToTable("Employees", tableBuilder =>
                    {
                        tableBuilder.IsTemporal();
                        buildAction.Property<DateTime>("PeriodStart").HasColumnName("PeriodStart");
                        buildAction.Property<DateTime>("PeriodEnd").HasColumnName("PeriodEnd");
                    });
                });

            });
        }


    }
}
