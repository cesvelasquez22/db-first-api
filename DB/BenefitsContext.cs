using System;
using System.Collections.Generic;
using DB.Models;
using Microsoft.EntityFrameworkCore;

namespace DB;

public partial class BenefitsContext : DbContext
{
    public BenefitsContext()
    {
    }

    public BenefitsContext(DbContextOptions<BenefitsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BenefitPlan> BenefitPlans { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeBenefitPlan> EmployeeBenefitPlans { get; set; }

    public virtual DbSet<EmployeeDependent> EmployeeDependents { get; set; }

    public virtual DbSet<EmployeeDependentBenefitPlan> EmployeeDependentBenefitPlans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BenefitPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BENEFIT___3214EC07AB2AD1FE");

            entity.ToTable("BENEFIT_PLANS");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EMPLOYEE__3214EC0765EFC416");

            entity.ToTable("EMPLOYEES");

            entity.Property(e => e.Salary).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<EmployeeBenefitPlan>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EMPLOYEE_BENEFIT_PLANS");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(d => d.BenefitPlan).WithMany()
                .HasForeignKey(d => d.BenefitPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Benef__47DBAE45");

            entity.HasOne(d => d.Employee).WithMany()
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Emplo__46E78A0C");
        });

        modelBuilder.Entity<EmployeeDependent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EMPLOYEE__3214EC07FFB015EB");

            entity.ToTable("EMPLOYEE_DEPENDENTS");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeDependents)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Emplo__44FF419A");
        });

        modelBuilder.Entity<EmployeeDependentBenefitPlan>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EMPLOYEE_DEPENDENT_BENEFIT_PLANS");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(d => d.BenefitPlan).WithMany()
                .HasForeignKey(d => d.BenefitPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Benef__4AB81AF0");

            entity.HasOne(d => d.EmployeeDependent).WithMany()
                .HasForeignKey(d => d.EmployeeDependentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Emplo__49C3F6B7");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
