using Microsoft.EntityFrameworkCore;
using University.Models;

namespace University.Data
{
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }
        public DbSet<ExamQuestion> ExamQuestions { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<CourseMaterial> CourseMaterials { get; set; }
        public DbSet<ProgramModel> Programms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Unique constraints

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.StudentNumber)
                .IsUnique();

            modelBuilder.Entity<Doctor>()
                .HasIndex(d => d.EmployeeNumber)
                .IsUnique();

            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.AdminNumber)
                .IsUnique();

            modelBuilder.Entity<Department>()
                .HasIndex(d => d.Code)
                .IsUnique();

            modelBuilder.Entity<Faculty>()
                .HasIndex(f => f.Code)
                .IsUnique();

            modelBuilder.Entity<ProgramModel>()
                .HasIndex(p => p.Code)
                .IsUnique();

            modelBuilder.Entity<Course>()
                .HasIndex(c => c.Code)
                .IsUnique();

            // Relationships
            // modelBuilder.Entity<Enrollment>()
            //     .HasOne(e => e.Student)
            //     .WithMany(s => s.Enrollments)
            //     .HasForeignKey(e => e.StudentId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // modelBuilder.Entity<Enrollment>()
            //     .HasOne(e => e.Course)
            //     .WithMany(c => c.Enrollments)
            //     .HasForeignKey(e => e.CourseId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // modelBuilder.Entity<ExamResult>()
            //     .HasOne(er => er.Student)
            //     .WithMany(s => s.ExamResults)
            //     .HasForeignKey(er => er.StudentId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // modelBuilder.Entity<AssignmentSubmission>()
            //     .HasOne(s => s.Student)
            //     .WithMany(s => s.AssignmentSubmissions)
            //     .HasForeignKey(s => s.StudentId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // modelBuilder.Entity<AssignmentSubmission>()
            //     .HasOne(s => s.Enrollment)
            //     .WithMany(s => s.AssignmentSubmissions)
            //     .HasForeignKey(s => s.EnrollmentId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // modelBuilder.Entity<ExamResult>()
            // .HasOne(e => e.Student)
            // .WithMany(e => e.ExamResults)
            // .HasForeignKey(e => e.StudentId)
            // .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Department>()
            .HasOne(d => d.HeadOfDepartment)
            .WithOne(d => d.Department)
            .OnDelete(DeleteBehavior.Restrict);

            // modelBuilder.Entity<Department>()
            // .HasMany<Doctor>()
            // .WithOne(d => d.Department);

            modelBuilder.Entity<Doctor>()
            .HasOne<Department>()
            .WithMany(d => d.Doctors)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Course>()
            .HasOne(c => c.PrerequisiteCourse)
            .WithMany(c => c.DependentCourses)
            .HasForeignKey(c => c.PrerequisiteCourseId)
            .OnDelete(DeleteBehavior.Restrict);

        }

    }
}