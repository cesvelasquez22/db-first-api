using System;
using DB;
using DB.Models;
using DBFirstAPI.DTOs;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;

namespace DBFirstAPI.Services;

public interface IEmployeeService
{
    public EmployeeResponseDTO Create(EmployeeDTO data);
    public List<EmployeeResponseDTO> GetAll();
    public EmployeeResponseDTO? GetById(int id);
    public EmployeeResponseDTO? Update(int id, UpdateEmployeeDTO data);
    public void Delete(int id);
}

public class EmployeeService(BenefitsContext context) : IEmployeeService
{
    private readonly BenefitsContext _context = context;
    public EmployeeResponseDTO Create(EmployeeDTO data)
    {
        try
        {
            var newEmployee = new Employee
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                Email = data.Email,
                Phone = data.Phone ?? string.Empty,
                HireDate = data.HireDate,
                Salary = data.Salary
            };

            _context.Employees.Add(newEmployee);
            _context.SaveChanges();
            return MapToResponse(newEmployee);
        }
        catch (Exception e)
        {
            throw new Exception($"Error creating employee: {e.Message}");
        }
    }
    public List<EmployeeResponseDTO> GetAll()
    {
        var employees = _context.Employees
            .AsNoTracking()
            .Include(e => e.EmployeeBenefitPlans)
            .ThenInclude(ebp => ebp.BenefitPlan)
            .ToList();
        var response = employees.Select(MapToResponse).ToList();
        return response;
    }
    public EmployeeResponseDTO? GetById(int id)
    {
        try
        {
            var employee = _context.Employees
                .AsNoTracking()
                .Include(e => e.EmployeeDependents)
                .FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return null;
            }
            return MapToResponse(employee);
        }
        catch (Exception e)
        {
            throw new Exception($"Error retrieving employee: {e.Message}");
        }
    }
    public EmployeeResponseDTO? Update(int id, UpdateEmployeeDTO data)
    {
        try
        {
            var employee = _context.Employees
                .Include(e => e.EmployeeBenefitPlans)
                .FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return null;
            }
            employee.FirstName = data.FirstName;
            employee.LastName = data.LastName;
            employee.Email = data.Email;
            employee.Phone = data.Phone ?? string.Empty;
            employee.HireDate = data.HireDate;
            employee.Salary = data.Salary;

            // create dependents if they don't exist, otherwise update existing ones
            // foreach (var dependent in data.Plans.SelectMany(p => p.Dependents))
            // {
            //     var existingDependent = employee.EmployeeDependents.FirstOrDefault(d => d.Email == dependent.Email);
            //     if (existingDependent != null)
            //     {
            //         existingDependent.FirstName = dependent.FirstName;
            //         existingDependent.LastName = dependent.LastName;
            //         existingDependent.Email = dependent.Email;
            //         existingDependent.Phone = dependent.Phone;
            //     }
            //     else
            //     {
            //         employee.EmployeeDependents.Add(new EmployeeDependent
            //         {
            //             FirstName = dependent.FirstName,
            //             LastName = dependent.LastName,
            //             Email = dependent.Email,
            //             Phone = dependent.Phone ?? string.Empty
            //         });
            //     }
            // }

            // Remove existing plans
            _context.EmployeeBenefitPlans.RemoveRange(employee.EmployeeBenefitPlans);
            employee.EmployeeBenefitPlans = [..data.Plans.Select(p => new EmployeeBenefitPlan
            {
                BenefitPlanId = p.PlanId,
                // EmployeeBenefitPlanDependents = [..employee.EmployeeDependents
                //     .Where(d => p.Dependents.Any(pd => pd.Id == d.Id))
                //     .Select(d => new EmployeeBenefitPlanDependent
                //     {
                //         EmployeeDependentId = d.Id
                //     })]
            })];

            _context.SaveChanges();
            return MapToResponse(employee);
        }
        catch (Exception e)
        {
            throw new Exception($"Error updating employee: {e.Message}");
        }
    }
    public void Delete(int id)
    {
        try
        {
            var employee = _context.Employees
                .Include(e => e.EmployeeBenefitPlans)
                // .Include(e => e.EmployeeDependents)
                .FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return;
            }
            if (employee.EmployeeDependents.Count > 0)
            {
                throw new Exception("Cannot delete employee with existing dependents");
            }
            _context.EmployeeBenefitPlans.RemoveRange(employee.EmployeeBenefitPlans);
            _context.Employees.Remove(employee);
            _context.SaveChanges();
        }
        catch (Exception e)
        {
            throw new Exception($"Error deleting employee: {e.Message}");
        }
    }
    private static EmployeeResponseDTO MapToResponse(Employee employee)
    {
        return new EmployeeResponseDTO
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            HireDate = employee.HireDate,
            Salary = employee.Salary,
            Plans = [.. employee.EmployeeBenefitPlans.Select(p => new EmployeePlanResponseDTO
            {
                PlanId = p.BenefitPlanId,
                PlanName = p.BenefitPlan.Name
            })]
        };
    }
}
