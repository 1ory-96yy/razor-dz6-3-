using Microsoft.EntityFrameworkCore;
using WebApplication6.Models;

namespace WebApplication6.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<LibBook> LibBooks { get; set; }
        public DbSet<LibAuthor> LibAuthors { get; set; }
        public DbSet<LibGenre> LibGenres { get; set; }
        public DbSet<LibBookGenre> LibBookGenres { get; set; }


        public DbSet<ShopCustomer> ShopCustomers { get; set; }
        public DbSet<ShopProduct> ShopProducts { get; set; }
        public DbSet<ShopOrder> ShopOrders { get; set; }
        public DbSet<ShopOrderItem> ShopOrderItems { get; set; }


        public DbSet<AcadStudent> AcadStudents { get; set; }
        public DbSet<AcadCourse> AcadCourses { get; set; }
        public DbSet<AcadEnrollment> AcadEnrollments { get; set; }
        public DbSet<AcadTeacher> AcadTeachers { get; set; }


        public DbSet<MedPatient> MedPatients { get; set; }
        public DbSet<MedDoctor> MedDoctors { get; set; }
        public DbSet<MedAppointment> MedAppointments { get; set; }
        public DbSet<MedPrescription> MedPrescriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LibBookGenre>().HasKey(bg => new { bg.LibBookId, bg.LibGenreId });
            modelBuilder.Entity<LibBookGenre>()
                .HasOne(bg => bg.LibBook)
                .WithMany(b => b.LibBookGenres)
                .HasForeignKey(bg => bg.LibBookId);
            modelBuilder.Entity<LibBookGenre>()
                .HasOne(bg => bg.LibGenre)
                .WithMany(g => g.LibBookGenres)
                .HasForeignKey(bg => bg.LibGenreId);
            modelBuilder.Entity<AcadStudent>().HasIndex(s => s.Email).IsUnique();
            modelBuilder.Entity<AcadTeacher>().HasIndex(t => t.Email).IsUnique();
            modelBuilder.Entity<MedPatient>().HasIndex(p => p.InsuranceNumber).IsUnique();
        }
    }
}
