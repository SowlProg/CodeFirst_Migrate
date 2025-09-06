using Exam.Models;
using Microsoft.EntityFrameworkCore;

namespace Exam.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Building> Buildings { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Faculty> Faculties { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Teacher> Teachers { get; set; } = null!;
        public DbSet<Subject> Subjects { get; set; } = null!;
        public DbSet<Lecture> Lectures { get; set; } = null!;
        public DbSet<Curator> Curators { get; set; } = null!;
        public DbSet<GroupCurator> GroupCurators { get; set; } = null!;

        public ApplicationContext()
        {
            // Удаляем и создаем базу при каждом создании контекста
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ExamDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Building)
                .WithMany(b => b.Departments)
                .HasForeignKey(d => d.BuildingId);

            modelBuilder.Entity<Department>()
                .HasOne(d => d.Faculty)
                .WithMany(f => f.Departments)
                .HasForeignKey(d => d.FacultyId);

            modelBuilder.Entity<Group>()
                .HasOne(g => g.Department)
                .WithMany(d => d.Groups)
                .HasForeignKey(g => g.DepartmentId);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Group)
                .WithMany(g => g.Students)
                .HasForeignKey(s => s.GroupId);

            modelBuilder.Entity<Lecture>()
                .HasOne(l => l.Group)
                .WithMany(g => g.Lectures)
                .HasForeignKey(l => l.GroupId);

            modelBuilder.Entity<Lecture>()
                .HasOne(l => l.Subject)
                .WithMany(s => s.Lectures)
                .HasForeignKey(l => l.SubjectId);

            modelBuilder.Entity<Lecture>()
                .HasOne(l => l.Teacher)
                .WithMany(t => t.Lectures)
                .HasForeignKey(l => l.TeacherId);

            modelBuilder.Entity<GroupCurator>()
                .HasKey(gc => new { gc.GroupId, gc.CuratorId });

            modelBuilder.Entity<GroupCurator>()
                .HasOne(gc => gc.Group)
                .WithMany(g => g.GroupCurators)
                .HasForeignKey(gc => gc.GroupId);

            modelBuilder.Entity<GroupCurator>()
                .HasOne(gc => gc.Curator)
                .WithMany(c => c.GroupCurators)
                .HasForeignKey(gc => gc.CuratorId);
        }
    }
}