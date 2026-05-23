using ITISystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ITISystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CrsResult> CrsResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Department -> Instructors (One-to-Many)
            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.Dept_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Course -> Instructors (One-to-Many)
            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Course)
                .WithMany(c => c.Instructors)
                .HasForeignKey(i => i.Crs_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Department -> Trainees (One-to-Many)
            modelBuilder.Entity<Trainee>()
                .HasOne(t => t.Department)
                .WithMany(d => d.Trainees)
                .HasForeignKey(t => t.Dept_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Department -> Courses (One-to-Many)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.Dept_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Course -> CrsResults (One-to-Many)
            modelBuilder.Entity<CrsResult>()
                .HasOne(cr => cr.Course)
                .WithMany(c => c.CrsResults)
                .HasForeignKey(cr => cr.Crs_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Trainee -> CrsResults (One-to-Many)
            modelBuilder.Entity<CrsResult>()
                .HasOne(cr => cr.Trainee)
                .WithMany(t => t.CrsResults)
                .HasForeignKey(cr => cr.Trainee_Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
