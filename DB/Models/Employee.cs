using System;
using System.Collections.Generic;

namespace DB.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public DateTime HireDate { get; set; }

    public decimal Salary { get; set; }

    public virtual ICollection<EmployeeBenefitPlan> EmployeeBenefitPlans { get; set; } = new List<EmployeeBenefitPlan>();

    public virtual ICollection<EmployeeDependent> EmployeeDependents { get; set; } = new List<EmployeeDependent>();
}
