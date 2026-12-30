using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using OrdinarySchool.Models;

namespace OrdinarySchool.Data;

public partial class OrdinarySchoolDbContext : DbContext
{
    public OrdinarySchoolDbContext()
    {
    }

    public OrdinarySchoolDbContext(DbContextOptions<OrdinarySchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<GradesStudent> GradesStudents { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=GUSTAFS-PC;Initial Catalog=OrdinarySchool;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__Class__CB1927C0EDB48F94");

            entity.ToTable("Class");

            entity.Property(e => e.ClassName).HasMaxLength(50);

            entity.HasOne(d => d.Employee).WithMany(p => p.Classes)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Class_Employee");

            entity.HasOne(d => d.Student).WithMany(p => p.Classes)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_Class_Student");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F1101C480EB");

            entity.ToTable("Employee");

            entity.Property(e => e.EmployeeName).HasMaxLength(50);
            entity.Property(e => e.Profession).HasMaxLength(50);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__Grades__54F87A57B67D9048");

            entity.Property(e => e.Grade1)
                .HasMaxLength(20)
                .HasColumnName("Grade");
        });

        modelBuilder.Entity<GradesStudent>(entity =>
        {
            entity.HasKey(e => e.GradesStudent1).HasName("PK__GradesSt__D8649007D941470A");

            entity.ToTable("GradesStudent");

            entity.Property(e => e.GradesStudent1).HasColumnName("GradesStudent");

            entity.HasOne(d => d.Grade).WithMany(p => p.GradesStudents)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_GradesStudent_Grades");

            entity.HasOne(d => d.Student).WithMany(p => p.GradesStudents)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_GradesStudent_Student");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__32C52B9906A36C70");

            entity.ToTable("Student");

            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PersonalId).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
