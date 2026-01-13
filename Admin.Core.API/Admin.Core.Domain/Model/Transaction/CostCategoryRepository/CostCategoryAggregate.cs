using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Transaction.CostCategoryRepository
{
    public class CostCategoryAggregate : BaseEntity
    {
      public string CostCategoryName{ get; set; }
      public int ContactId{ get; set; }
      public bool IsEmployeeWise { get; set; }
      public bool IsBranchWise { get; set; }
      public bool IsVehicleWise { get; set; }
    }
}
