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

    public virtual DbSet<EmployeeBenefitPlanDependent> EmployeeBenefitPlanDependents { get; set; }

    public virtual DbSet<EmployeeDependent> EmployeeDependents { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BenefitPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BENEFIT___3214EC078DEECA03");

            entity.ToTable("BENEFIT_PLANS");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EMPLOYEE__3214EC075308B6E0");

            entity.ToTable("EMPLOYEES");

            entity.Property(e => e.Salary).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<EmployeeBenefitPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EMPLOYEE__3214EC0772D69452");

            entity.ToTable("EMPLOYEE_BENEFIT_PLANS");

            entity.HasOne(d => d.BenefitPlan).WithMany(p => p.EmployeeBenefitPlans)
                .HasForeignKey(d => d.BenefitPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Benef__7E37BEF6");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeBenefitPlans)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Emplo__7D439ABD");
        });

        modelBuilder.Entity<EmployeeBenefitPlanDependent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EMPLOYEE__3214EC07A5A6E566");

            entity.ToTable("EMPLOYEE_BENEFIT_PLAN_DEPENDENTS");

            entity.HasOne(d => d.EmployeeBenefitPlan).WithMany(p => p.EmployeeBenefitPlanDependents)
                .HasForeignKey(d => d.EmployeeBenefitPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Emplo__02084FDA");

            entity.HasOne(d => d.EmployeeDependent).WithMany(p => p.EmployeeBenefitPlanDependents)
                .HasForeignKey(d => d.EmployeeDependentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Emplo__01142BA1");
        });

        modelBuilder.Entity<EmployeeDependent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EMPLOYEE__3214EC07DB863C6B");

            entity.ToTable("EMPLOYEE_DEPENDENTS");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeDependents)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__EMPLOYEE___Emplo__6EF57B66");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
