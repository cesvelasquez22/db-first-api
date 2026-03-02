using System;

namespace DBFirstAPI.DTOs;

public class EmployeePlanDTO
{
    public int PlanId { get; set; }
    public List<EmployeeDependentDTO> Dependents { get; set; } = [];
}

public class EmployeePlanResponseDTO
{
    public int PlanId { get; set; }
    public string? PlanName { get; set; }
    public List<EmployeeDependentResponseDTO> Dependents { get; set; } = [];
}
