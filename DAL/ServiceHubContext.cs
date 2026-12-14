using Microsoft.EntityFrameworkCore;


namespace DAL
{
    public class ServiceHubContext : DbContext
    {
        // הגדרת 6 הטבלאות שייווצרו במסד הנתונים
        public DbSet<Category> Categories { get; set; }
        public DbSet<Technician> Technicians { get; set; }
        public DbSet<TechnicianService> TechnicianServices { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<Review> Reviews { get; set; }

        // הגדרת החיבור ל-SQL Server המקומי (LocalDB)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DBServiceHub;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            }
        }

        // הגדרות קשרים מתקדמות למניעת התנגשות מחיקה ב-SQL Server
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Technician)
                .WithMany(t => t.Reviews)
                .HasForeignKey(r => r.TechnicianId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ServiceRequest>()
                .Property(r => r.Status)
                .HasDefaultValue("Pending");
            modelBuilder.Entity<ServiceRequest>()
                .HasOne(r => r.Client)
                .WithMany(c => c.ServiceRequests)
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 10, Name = "Plumbing" },
                new Category { Id = 11, Name = "Electricity" }
            );

        }
    }
}