using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Admin.ContactRepository
{
    public class ContactAggregate : BaseEntity
    {
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }        
        public string LastName { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public int UserSecurityQuestionId { get; set; }
        public string SecurityAnswer { get; set; }
        public long PhoneNo { get; set; }
        public string EmailId { get; set; }
        public long Mobile { get; set; }
        public string DateOfBirth { get; set; }
        public string PrimaryAddress { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Role { get; set; }
        public string RoleIds { get; set; }
        public int BranchId { get; set; }
        public int AreaId { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public int ReportingAuthorityId { get; set; }
        public string JoiningDate { get; set; }
        public string LicenceType { get; set; }
        public string Pan { get; set; }
        public string Access { get; set; }
        public string OperatingBranch { get; set; }
        public string OperatingBranchCode { get; set; }
        public string AccessClassIds { get; set; }
        public string MaritalStatus { get; set; }
        public string ConfirmDate { get; set; }
        public string Aadhar { get; set; }
        public string ESINo { get; set; }
        public string PFNo { get; set; }
        public string UAN { get; set; }
        public string EmpCode { get; set; }
        public string PunchingCode { get; set; }
        public string WorkLocation { get; set; }
        public string BankName { get; set; }
        public string BankAccountNo { get; set; }
        public string BankIFSCCode { get; set; }
        public bool IsPermanent { get; set; }
        public bool IsAbscond { get; set; }
        public string BranchName { get; set; }
        public string DesignationRole { get; set; }
        public string DesignationRoleId { get; set; }
        public string FullName { get; set; }
        public string OfficialEmailId { get; set; }
        public string Location { get; set; }        
        public string Gender { get; set; }
        public string DocumentDateOfBirth { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public bool IsFranchisee { get; set; }
        public string SpouseName { get; set; }
        public string BloodGroup { get; set; }
        public string EmergencyContact { get; set; }
        public string TemporaryAddress { get; set; }
        public int CostCenterId { get; set; }
        public string LetterDocumentName { get; set; }
        public string CurrentTime { get; set; } = string.Format("{0:HH:mm:ss}", DateTime.Now);
        public List<EmployeeCategoryAggregate> EmployeeCategories { get; set; }
    }

    public class EmployeeCategoryAggregate : BaseEntity
    {
        public int CandidateId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryValue { get; set; }
        public string CategoryEffectiveFrom { get; set; }
        public string CategoryEffectiveTo { get; set; }
    }
}
