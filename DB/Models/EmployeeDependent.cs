using System;
using System.Collections.Generic;

namespace DB.Models;

public partial class EmployeeDependent
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public int EmployeeId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<EmployeeBenefitPlanDependent> EmployeeBenefitPlanDependents { get; set; } = new List<EmployeeBenefitPlanDependent>();
}
