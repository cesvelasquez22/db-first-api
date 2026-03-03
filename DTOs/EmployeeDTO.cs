using System;

namespace DBFirstAPI.DTOs;

public class EmployeeDTO
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
}
public class UpdateEmployeeDTO : EmployeeDTO
{
    public List<EmployeePlanDTO> Plans { get; set; } = [];
}
public class EmployeeResponseDTO
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
    public List<EmployeeDependentDTO> Dependents { get; set; } = [];
    public List<EmployeePlanResponseDTO> Plans { get; set; } = [];
}
