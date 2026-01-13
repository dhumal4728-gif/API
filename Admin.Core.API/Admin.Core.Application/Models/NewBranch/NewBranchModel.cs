using Admin.Core.Application.Models.Admin.Contact;
using Admin.Core.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.NewBranch
{
    public class NewBranchModel
    {
        public string Name { get; set; }
        public string BranchType { get; set; }
        public string ControllingBranch { get; set; }
        public string Address { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public int CityId { get; set; } 
        public int AreaId { get; set; }
        public int Pincode { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string BranchDocument { get; set; }
        public int BranchCode { get; set; }
        public int IsClusterGmApproval { get; set; }
        public string ControllingHub { get; set; }
        public int LoginUserId { get; set; }
        public int CompanyContriPerc { get; set; }
        public string DepositAmount { get; set; }
        public string RentPerMonth { get; set; } 
        public RequisitionModel Requisition { get; set; }
        public List<ContactModel> NewBranchContactModel { get; set; }



    }


    public class RequisitionModel 
    {
        public string PurchaseType { get; set; }
        public string RequisitionDate { get; set; }
        public string RequisitionName { get; set; }
        public string RequisitionDesignation { get; set; }
        public string RequisitionNumber { get; set; }
        public int BranchId { get; set; }
        public string BranchType { get; set; }
        public int StatusId { get; set; }
        public string Remarks { get; set; }
        public string Department { get; set; }
        public string ImagePath { get; set; }
        public int RequestType { get; set; }
        public bool IsFranchisee { get; set; }
        public int UserId { get; set; }
        public List<RequisitionItemsModel> RequisitionItems { get; set; }
    }

    public class RequisitionItemsModel 
    {
        public int RequisitionId { get; set; }
        public string RequisitionNumber { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int Quantity { get; set; }

        public int GMQuantity { get; set; }
        public int ItemId { get; set; }
        public double PerUnitPrice { get; set; }
        public int OpeningStock { get; set; }
        public string Reason { get; set; }
        public string RequestType { get; set; }
        public int ApprovalOfficerId { get; set; }
        public int AdminId { get; set; }
        public string AssetCode { get; set; }
        public string UniqueAssetCode { get; set; }
        public string ItemPhotoPath { get; set; }
        public int UserId { get; set; }
        public string ImageName { get; set; }
        public byte[] ImageData { get; set; }

        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string ItemName { get; set; }
        public long ItemStock { get; set; }
        public long BranchStock { get; set; }
    }


    public class NewBranchOtherDetailsModel
    {
         public GodownDetailModel GodownDetailModel { get; set; }
        public int NewBranchId { get; set; }


    }

    public class ContactModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string FullName { get; set; }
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
        public bool IsActive { get; set; }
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
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public int TotalCount { get; set; }
        public int TotalRecords { get; set; }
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
        public string Gender { get; set; }
        public string DocumentDateOfBirth { get; set; }
        public string Location { get; set; }
        public string OfficialEmailId { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public bool IsFranchisee { get; set; }
        public string SpouseName { get; set; }
        public string BloodGroup { get; set; }
        public string EmergencyContact { get; set; }
        public string TemporaryAddress { get; set; }
        public string oldEmployeeCode { get; set; }
        public int CostCenterId { get; set; }
        public int OldReportingAuthorityId { get; set; }
        public string LetterDocumentName { get; set; }
        public string CurrentTime { get; set; }
        public string ProfilePicName { get; set; }
        public string ProfilePicBase64 { get; set; }
        public byte[] ProfilePic { get; set; }
        public string Qualification { get; set; }
        public string YearOfPassing { get; set; }
        public bool IsForEtransSupervisor { get; set; }
        public long EtransLedgerId { get; set; }

        public List<EmployeeCategoryModel> EmployeeCategories { get; set; }
    }

    public class GodownDetailModel
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        //public string GodownOwnerName { get; set; }
        public string RoomType { get; set; }
        public string ReplacementRoomType { get; set; }
        public int RoomTypeId { get; set; }
        public long MobileNo { get; set; }
        public int ReplacementGodownId { get; set; }
        public string GodownType { get; set; }
        public float RecoverAmount { get; set; }
        public string RecoverPaymentType { get; set; }
        public string RecoverChequeCopyPath { get; set; }
        public bool IsRecoveryAmountPaid { get; set; }
        public string RecoveryReceivedDate { get; set; }
        public string RecoveryVoucherNo { get; set; }
        public string RecoveryOtherDetails { get; set; }
        public string IsRecoveryAmountPaidStatus { get; set; }
        public float BalanceAmount { get; set; }
        public float ActualBalanceAmount { get; set; }
        public float ElectricityAmount { get; set; }
        public string ElectricityRemark { get; set; }
        public float ConstructionAmount { get; set; }
        public string ConstructionRemarks { get; set; }
        //public string GodownOwnerBankName { get; set; }
        //public string GodownOwnerBankAccountNumber { get; set; }
        //public string GodownOwnerBankIFSCCode { get; set; }
        //public string GodownOwnerPanNumber { get; set; }
        //public string GodownOwnerAadharNumber { get; set; }
        //public string GodownOwnerEmailId { get; set; }
        public string GodownAddress { get; set; }
        public int GodownStateId { get; set; }
        public string GodownStateName { get; set; }
        public int GodownDistrictId { get; set; }
        public string GodownDistrictName { get; set; }
        public int GodownCityId { get; set; }
        public string GodownCityName { get; set; }
        public int GodownPinCode { get; set; }
        //public string OwnerAddress { get; set; }
        //public int OwnerStateId { get; set; }
        //public string OwnerStateName { get; set; }
        //public int OwnerDistrictId { get; set; }
        //public string OwnerDistrictName { get; set; }
        //public int OwnerCityId { get; set; }
        //public string OwnerCityName { get; set; }
        //public int OwnerPinCode { get; set; }
        //public string CheckPaymentName { get; set; }
        public string DescriptionOfPremises { get; set; }
        public bool IsDhakkaAvailable { get; set; }
        public string IsDhakkaAvailableStatus { get; set; }
        public bool IsGodownInsured { get; set; }
        public string IsGodownInsuredStatus { get; set; }
        public float DepositAmount { get; set; }
        public string BrokerName { get; set; }
        public long BrokerMobileNo { get; set; }
        public float BrokerageCharges { get; set; }
        public string BrokerBankName { get; set; }
        public string BrokerBankAccountNumber { get; set; }
        public string BrokerBankIFSCCode { get; set; }
        public string BrokerPanNumber { get; set; }
        public string BrokerAadharNumber { get; set; }
        public string BrokerEmailId { get; set; }
        public string BrokerAddress { get; set; }
        public int BrokerStateId { get; set; }
        public string BrokerStateName { get; set; }
        public int BrokerDistrictId { get; set; }
        public string BrokerDistrictName { get; set; }
        public int BrokerCityId { get; set; }
        public string BrokerCityName { get; set; }
        public int BrokerPinCode { get; set; }
        public string BrokerDocumentPath { get; set; }
        public string AggrementFromDate { get; set; }
        public string AggrementToDate { get; set; }
        public string InhandDate { get; set; }

        public float AggrementPeriodInMonth { get; set; }
        public string RentType { get; set; }
        public float RentAmountPerMonth { get; set; }
        public string RentPaymentDate { get; set; }
        public int Area { get; set; }
        public int FrontSizeArea { get; set; }
        public int BuidUpArea { get; set; }
         public int CarpetArea { get; set; }

        public string Structure { get; set; }
        public int StructureId { get; set; }
        public string Flooring { get; set; }
        public int FlooringId { get; set; }
        public string OtherTaxesIfAny { get; set; }
        public float MaintenanceAmount { get; set; }
        public string MaintenanceRemark { get; set; }
        public string IncreaseTerm { get; set; }
        public float IncreasePercentage { get; set; }
        public string GodownShutterDirection { get; set; }
        public string WashRoomLocation { get; set; }
        public bool IsDrinkingWaterFacility { get; set; }
        public string IsDrinkingWaterFacilityStatus { get; set; }
        public bool IsTDSApplicable { get; set; }
        public string IsTDSApplicableStatus { get; set; }
        public string ContractDocumentPath { get; set; }
        public string ElectricityDetails { get; set; }
        public int ElectricityDetailsId { get; set; }
        public string BillerName { get; set; }
        public int BillerId { get; set; }
        public string ConsumerNumber { get; set; }
        public string BUNumber { get; set; }
        public string MeterNumber { get; set; }
        public float FixCharges { get; set; }
        public string ElectricityDocumentPath { get; set; }
        public string AreaUnitOfMeasure { get; set; }
        public string FrontSizeUnitOfMeasure { get; set; }
        public string BuildUpUnitOfMeasure { get; set; }
        public bool IsDepositPaid { get; set; }
        public string IsDepositPaidStatus { get; set; }
        public string DepositPaymentDate { get; set; }
        public string DepositVoucherNo { get; set; }
        public bool IsBrokeragePaid { get; set; }
        public string IsBrokeragePaidStatus { get; set; }
        public string BrokeragePaymentDate { get; set; }
        public string BrokerageVoucherNo { get; set; }
        public bool IsFixChargesPaid { get; set; }
        public string IsFixChargesPaidStatus { get; set; }
        public string FixChargesPaymentDate { get; set; }
        public string FixChargesVoucherNo { get; set; }
        public int AdminApprovalRoleId { get; set; }
        public string AdminApprovalName { get; set; }
        public string AdminApprovalDate { get; set; }
        public int StatusId { get; set; }
        public string DepositPaidRemarks { get; set; }
        public string BrokeragePaidRemarks { get; set; }
        public string FixChargesPaidRemarks { get; set; }
        public string RecoveryPaidRemarks { get; set; }
        public string RecoveryPerson1Name { get; set; }
        public string RecoveryPerson2Name { get; set; }
        public float RatePerSqFtMtr { get; set; }
        public string BillPaymentDate { get; set; }
        public bool IsElectricityIncludedInRent { get; set; }
        public string IsElectricityIncludedInRentDesc { get; set; }
        public float ParkingArea { get; set; }
        public string AdjustedRentMonth { get; set; }
        public string RoleId { get; set; }
        public int ReplacementRoomTypeId { get; set; }
        public string Remarks { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }


        //new fields

        public int NumberOfShutters { get; set; }
        public string ShutterRemark { get; set; }

        public string WashroomForDriver { get; set; }
        public string WashroomForFemale { get; set; } 
        public string WashroomForLabour { get; set; }
        public string WashroomForOfficeMale { get; set; }
        public string WashroomRemark { get; set; }

        public string DrinkingWaterFacility { get; set; }
        public string WaterFacilityRemark { get; set; }

        public string NameOnBill { get; set; }
        public string ElectricityChargesType { get; set; }
        public string ElectricityConnection { get; set; }
        public string ElectricityPaymentType { get; set; }

      
        public string EffectiveDate { get; set; }
        public string PosessionDate { get; set; } 
        public string RentAgreementRemark { get; set; }

        public string GodownInsurer { get; set; }
        public string InsuranceNumber { get; set; }
        public string PercPayToFranchise { get; set; }
        public string? GodownCreatedBy { get; set; }
        public DateTime? IncrementalFromDate { get; set; }
        public DateTime? IncrementalToDate { get; set; }
        public int IncrementalAmount { get; set; }
        public bool IsRenewal { get; set; }


        public List<GodownOwnerDetailsModel> OwnerDetails { get; set; }
    }

    public class GodownOwnerDetailsModel
    {
        public int Id { get; set; } 
        public int BranchId { get; set; }
        public int GodownId { get; set; }
        public string BranchName { get; set; }
        public string GodownOwnerName { get; set; }
        public string CheckPaymentName { get; set; }
        public long MobileNo { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string BankIFSCCode { get; set; }
        public string PanNo { get; set; }
        public string AadharCardNo { get; set; }
        public string EmailId { get; set; }
        public string OwnerAddress { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public int CityId { get; set; }
        public long Pincode { get; set; }
        public float RentPerPerson { get; set; }
        public string OwnerDocumentPath { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }

        public string StateName { get; set; }
        public string DistrictName { get; set; }
        public string CityName { get; set; }

        //new fields

        public string CIN { get; set; } 
        public string MOA { get; set; } 
        public string MSME { get; set; }
        public string DepositPerPerson { get; set; }
        public string GSTDeclaration { get; set; }
        public string GSTNumber { get; set; }
        public string IsAadharPanLinked { get; set; }
        public string OwnershipType { get; set; }
        public int RentLinkLedger { get; set; } 
        public string DepositLinkLedger { get; set; }

       
    }
}
