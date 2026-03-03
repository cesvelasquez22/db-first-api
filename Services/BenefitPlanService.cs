using System;
using DB;
using DB.Models;
using DBFirstAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DBFirstAPI.Services;

public interface IBenefitPlanService
{
    public BenefitPlanResponseDTO Create(BenefitPlanDTO data);
    public List<BenefitPlanResponseDTO> GetAll();
    public BenefitPlanResponseDTO? GetById(int id);
    public BenefitPlanResponseDTO? Update(int id, UpdateBenefitPlanDTO data);
}
public class BenefitPlanService(BenefitsContext context) : IBenefitPlanService
{
    private readonly BenefitsContext _context = context;
    public BenefitPlanResponseDTO Create(BenefitPlanDTO data)
    {
        try
        {
            var newPlan = new BenefitPlan
            {
                Name = data.Name
            };

            _context.BenefitPlans.Add(newPlan);
            _context.SaveChanges();
            return MapToResponse(newPlan);
        }
        catch (Exception e)
        {
            throw new Exception($"Error creating benefit plan: {e.Message}");
        }
    }
    public List<BenefitPlanResponseDTO> GetAll()
    {
        var plans = _context.BenefitPlans
            .AsNoTracking()
            .ToList();
        var response = plans.Select(MapToResponse).ToList();
        return response;
    }
    public BenefitPlanResponseDTO? GetById(int id)
    {
        try
        {
            var plan = _context.BenefitPlans
                .AsNoTracking()
                .Include(p => p.EmployeeBenefitPlans)
                    .ThenInclude(ebp => ebp.Employee)
                .Include(p => p.EmployeeBenefitPlans)
                    .ThenInclude(ebp => ebp.EmployeeBenefitPlanDependents)
                    .ThenInclude(ebpd => ebpd.EmployeeDependent)
                .FirstOrDefault(p => p.Id == id);
            if (plan == null)
            {
                return null;
            }
            return MapToResponse(plan);
        }
        catch (Exception e)
        {
            throw new Exception($"Error retrieving benefit plan: {e.Message}");
        }
    }
    public BenefitPlanResponseDTO? Update(int id, UpdateBenefitPlanDTO data)
    {
        try
        {
            var plan = _context.BenefitPlans
                .Include(p => p.EmployeeBenefitPlans)
                    .ThenInclude(bp => bp.Employee)
                    .ThenInclude(ebp => ebp.EmployeeDependents)
                .FirstOrDefault(p => p.Id == id);
            if (plan == null)
            {
                return null;
            }
            plan.Name = data.Name ?? plan.Name;

            if (data.Employees.Count > 0)
            {
                _context.EmployeeBenefitPlans.RemoveRange(plan.EmployeeBenefitPlans);
                plan.EmployeeBenefitPlans = [.. data.Employees.Select(e => new EmployeeBenefitPlan
                {
                    EmployeeId = e.Id,
                    EmployeeBenefitPlanDependents = [.. e.Dependents.Select(d =>
                    {
                        return new EmployeeBenefitPlanDependent
                        {
                            EmployeeDependentId = d.Id ?? 0
                        };
                    })]
                })];
            }
            _context.SaveChanges();
            return MapToResponse(plan);
        }
        catch (Exception e)
        {
            throw new Exception($"Error updating benefit plan: {e.Message}");
        }
    }
    private static BenefitPlanResponseDTO MapToResponse(BenefitPlan plan)
    {
        return new BenefitPlanResponseDTO
        {
            Id = plan.Id,
            Name = plan.Name,
            Employees = [.. plan.EmployeeBenefitPlans.Select(ebp => new EmployeeInPlanDTO
            {
                Id = ebp.Employee.Id,
                FirstName = ebp.Employee.FirstName,
                LastName = ebp.Employee.LastName,
                Dependents = [.. ebp.EmployeeBenefitPlanDependents
                    .Select(ebpd => new EmployeeDependentDTO
                    {
                        Id = ebpd.EmployeeDependent.Id,
                        FirstName = ebpd.EmployeeDependent.FirstName,
                        LastName = ebpd.EmployeeDependent.LastName,
                        Email = ebpd.EmployeeDependent.Email,
                        Phone = ebpd.EmployeeDependent.Phone,
                    })]
            })]
        };
    }
}
