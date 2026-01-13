using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Constants
{
    public enum SqlMode
    {
        [Description("insert")]
        Insert,
        [Description("update")]
        Update,
        [Description("delete")]
        Delete,
        [Description("select")]
        Select,
        [Description("all")]
        All,
        [Description("paging")]
        Paging
    }

    public enum PasswordMode
    {
        [Description("reset")]
        Reset,
        [Description("securityQuestion")]
        SecurityQuestion
    }

    public enum EventType
    {
        [Description("requisitionSuccess")]
        RequisitionSuccess,
        [Description("dispatchSuccess")]
        DispatchSuccess,
        [Description("dispatchRejected")]
        DispatchRejected,
        [Description("dispatchSave")]
        DispatchSave,
        [Description("requisitionApproved")]
        RequisitionApproved,
        [Description("requisitionRejected")]
        RequisitionRejected,
        [Description("visitingCard")]
        VisitingCard,
        [Description("employeeIdCard")]
        EmployeeIdCard
    }

    public class StatusCodes
    {
        public const int Success = 200;
        public const int NotFound = 404;
        public const int BadRequest = 400;
        public const int InternalServerError = 500;
        public const int BadRequestGateway = 502;
    }

    public enum DocumentType
    {
        [Description("voucher")]
        Voucher,
        [Description("billPayment")]
        BillPayment,
        [Description("billBooking")]
        BillBooking,
        [Description("branchExpense")]
        BranchExpense,
        [Description("tdsPayment")]
        TDSPayment
    }

    public enum ImportType
    {
        [Description("MainGroup")]
        MainGroup = 1,
        [Description("SubGroup")]
        SubGroup = 2,
        [Description("Ledger")]
        Ledger = 3,
        [Description("CostCenter")]
        CostCenter = 4,
        [Description("CostCategory")]
        CostCategory = 5,
        [Description("LedgerToCostCategory")]
        LedgerToCostCategory = 6,
        [Description("CostCategoryToCostCenter")]
        CostCategoryToCostCenter = 7,
        [Description("BranchMaster")]
        BranchMaster = 8
    }

    public partial class ClaimTypes
    {
        public const string Id = "id";
        public const string FirstName = "firstName";
        public const string LastName = "lastName";
        public const string Name = "name";
        public const string LoginId = "loginId";
        public const string Email = "email";
        public const string UserType = "userType";
        public const string BrachId = "branchId";
        public const string AreaId = "areaId";
        public const string DistrictId = "districtId";
        public const string Designation = "designation";
        public const string DesignationId = "designationId";
        public const string ReportingAuthorityId = "reportingAuthorityId";
        public const string Role = "role";
        public const string EmployeeCode = "employeeCode";
        public const string Department = "department";
        public const string DepartmentId = "departmentId";
        public const string DateOfJoining = "dateOfJoining";
        public const string BranchName = "branchName";
        public const string AccessClassIds = "accessClassIds";
        public const string RoleIds = "roleIds";
        public const string TeamId = "teamId";
        public const string GroupedCity = "groupedCity";
        public const string Gender = "gender";
        public const string IsPasswordChanged = "isPasswordChanged";
        public const string DesignationRoleId = "designationRoleId";
        public const string DesignationRole = "designationRole";
        public const string PasswordChangedDate = "passwordChangedDate";
        public const string IsHOD = "isHOD";
        public const string CandidateId = "candidateId";
        public const string Identifier = "identifier";
        public const string Location = "location";
        public const string TravellingMode = "travellingMode";
        public const string Budget = "budget";
        public const string IsHRAccess = "isHRAccess";
        public const string IsAdminAccess = "isAdminAccess";
        public const string IsDVRAccess = "isDVRAccess";
        public const string IsTruckAccess = "isTruckAccess";
        public const string IsContainerAccess = "isContainerAccess";
        public const string CurrentDate = "currentDate";
    }

    public enum ResponseType
    {
        [Description("Error")]
        Error
    }

    public enum ItemRequestType
    {
        [Description("category")]
        Category,
        [Description("subcategory")]
        SubCategory
    }
}
