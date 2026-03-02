using System;
using System.Collections.Generic;

namespace DB.Models;

public partial class EmployeeBenefitPlanDependent
{
    public int Id { get; set; }

    public int EmployeeDependentId { get; set; }

    public int EmployeeBenefitPlanId { get; set; }

    public virtual EmployeeBenefitPlan EmployeeBenefitPlan { get; set; } = null!;

    public virtual EmployeeDependent EmployeeDependent { get; set; } = null!;
}
