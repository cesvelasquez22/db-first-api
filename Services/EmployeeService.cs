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
    public EmployeeResponseDTO? GetById(int id, string? options);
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
        var employees = GetEmployeeQuery().ToList();
        var response = employees.Select(MapToResponse).ToList();
        return response;
    }
    public EmployeeResponseDTO? GetById(int id, string? options)
    {
        try
        {
            var employee = GetEmployeeQuery(options).FirstOrDefault(e => e.Id == id);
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
                .Include(e => e.EmployeeDependents)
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

            // Process all unique dependents first
            var allDependents = data.Plans.SelectMany(p => p.Dependents).DistinctBy(d => d.Email);
            foreach (var dependent in allDependents)
            {
                if (dependent.Id != null)
                {
                    var existingDependent = employee.EmployeeDependents.FirstOrDefault(d => d.Id == dependent.Id);
                    if (existingDependent != null)
                    {
                        existingDependent.FirstName = dependent.FirstName;
                        existingDependent.LastName = dependent.LastName;
                        existingDependent.Email = dependent.Email;
                        existingDependent.Phone = dependent.Phone;
                    }
                }
                else
                {
                    var newDependent = new EmployeeDependent
                    {
                        FirstName = dependent.FirstName,
                        LastName = dependent.LastName,
                        Email = dependent.Email,
                        Phone = dependent.Phone ?? string.Empty
                    };
                    employee.EmployeeDependents.Add(newDependent);
                }
            }

            // Save to get IDs for new dependents
            _context.SaveChanges();

            // Remove existing plans
            if (data.Plans.Count > 0)
            {
                _context.EmployeeBenefitPlans.RemoveRange(employee.EmployeeBenefitPlans);
                employee.EmployeeBenefitPlans = [..data.Plans.Select(p => new EmployeeBenefitPlan
                {
                    BenefitPlanId = p.PlanId,
                    EmployeeBenefitPlanDependents = [..p.Dependents.Select(d =>
                    {
                        var dep = employee.EmployeeDependents.First(ed =>
                            d.Id > 0 ? ed.Id == d.Id : ed.Email == d.Email);
                        return new EmployeeBenefitPlanDependent
                        {
                            EmployeeDependentId = dep.Id
                        };
                    })]
                })];
            }

            _context.SaveChanges();

            // Reload with all navigation properties
            var updatedEmployee = GetEmployeeQuery("plans")
                .First(e => e.Id == id);

            return MapToResponse(updatedEmployee);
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
                .Include(e => e.EmployeeDependents)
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
    private IQueryable<Employee> GetEmployeeQuery(string? options = "dependents")
    {
        var query = _context.Employees.AsNoTracking();

        if (string.IsNullOrEmpty(options))
            return query;

        var optionsList = options.Split(',').Select(o => o.Trim().ToLower()).ToHashSet();

        if (optionsList.Contains("dependents"))
            query = query.Include(e => e.EmployeeDependents);

        if (optionsList.Contains("plans"))
            query = query
                .Include(e => e.EmployeeBenefitPlans)
                .ThenInclude(ebp => ebp.BenefitPlan)
                .Include(e => e.EmployeeBenefitPlans)
                .ThenInclude(ebp => ebp.EmployeeBenefitPlanDependents)
                .ThenInclude(ebpd => ebpd.EmployeeDependent);

        return query;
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
            Dependents = [.. employee.EmployeeDependents.Select(d => new EmployeeDependentDTO
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Email = d.Email,
                Phone = d.Phone
            })],
            Plans = [.. employee.EmployeeBenefitPlans.Select(p => new EmployeePlanResponseDTO
            {
                PlanId = p.BenefitPlanId,
                PlanName = p.BenefitPlan.Name,
                Dependents = [.. p.EmployeeBenefitPlanDependents.Select(d => new EmployeeDependentDTO
                {
                    Id = d.EmployeeDependent.Id,
                    FirstName = d.EmployeeDependent.FirstName,
                    LastName = d.EmployeeDependent.LastName,
                    Email = d.EmployeeDependent.Email,
                    Phone = d.EmployeeDependent.Phone
                })]
            })]
        };
    }
}
