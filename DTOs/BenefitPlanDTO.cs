using System;

namespace DBFirstAPI.DTOs;

public class BenefitPlanDTO
{
    public string Name { get; set; } = string.Empty;
}
public class UpdateBenefitPlanDTO : BenefitPlanDTO
{
    public List<EmployeeInPlanDTO> Employees { get; set; } = new List<EmployeeInPlanDTO>();
}
public class BenefitPlanResponseDTO : BenefitPlanDTO
{
    public int Id { get; set; }
    public List<EmployeeInPlanDTO> Employees { get; set; } = new List<EmployeeInPlanDTO>();
}
public class EmployeeInPlanDTO
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public List<EmployeeDependentDTO> Dependents { get; set; } = [];
}
