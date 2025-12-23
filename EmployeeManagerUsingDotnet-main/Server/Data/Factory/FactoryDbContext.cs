using Microsoft.EntityFrameworkCore;

namespace Server.Data.Factory
{
    public class FactoryDbContext : DbContext
    {
        public FactoryDbContext(DbContextOptions<FactoryDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .ToTable("Employee")
                .HasKey(e => e.Empno);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Ename)
                .HasDefaultValue(string.Empty);


            modelBuilder.Entity<Department>()
                .ToTable("Dept")
                .HasKey(d => d.Deptno);

            modelBuilder.Entity<Department>()
                .Property(d => d.Dname)
                .HasDefaultValue(string.Empty);

            modelBuilder.Entity<Department>()
                .Property(d => d.Location)
                .HasDefaultValue(string.Empty);
        }
    }
}
