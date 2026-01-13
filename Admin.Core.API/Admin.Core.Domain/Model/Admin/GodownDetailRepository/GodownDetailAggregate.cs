using Admin.Core.Domain.Core;
using System.Collections.Generic;

namespace Admin.Core.Domain.Model.Admin.GodownDetailRepository
{
    public class GodownDetailAggregate : BaseEntity
    {
        public int BranchId { get; set; }
        //public string GodownOwnerName { get; set; }
        // public string RoomType { get; set; }
        public int RoomType { get; set; }

        public string ModifiedBy { get; set; }
        public string RoleId { get; set; }

        public int Id { get; set; }

        public long MobileNo { get; set; }
        // public string ReplacementRoomType { get; set; }
        // public string replaceRoomType { get; set; }
        public int replaceGodown { get; set; }
        public string GodownType { get; set; }
        public float RecoverAmount { get; set; }
        public string recoverPaymentDetail { get; set; }
        public string RecoverChequeCopyPath { get; set; }
        public string RecoveryOtherDetails { get; set; }
        public float BalanceAmount { get; set; }
        public float ElectricityAmount { get; set; }
        //public string ElectricityRemark { get; set; }
        public float ConstructionAmount { get; set; }
        public string ConstructionRemark { get; set; }
        //public string GodownOwnerBankName { get; set; }
        //public string GodownOwnerBankAccountNumber { get; set; }
        //public string GodownOwnerBankIFSCCode { get; set; }
        //public string GodownOwnerPanNumber { get; set; }
        //public string GodownOwnerAadharNumber { get; set; }
        //public string GodownOwnerEmailId { get; set; }
        public string GodownAddress { get; set; }
        public int GodownStateId { get; set; }
        public int GodownDistrictId { get; set; }
        public int GodownCityId { get; set; }
        public string Remarks { get; set; }

        //public int GodownPinCode { get; set; }
        public int pinCode { get; set; }
        //public string OwnerAddress { get; set; }
        //public int OwnerStateId { get; set; }
        //public int OwnerDistrictId { get; set; }
        //public int OwnerCityId { get; set; }
        //public int OwnerPinCode { get; set; }
        //public string CheckPaymentName { get; set; }
        public string DescriptionOfPremises { get; set; }
        //public bool IsDhakkaAvailable { get; set; }
        public bool DhakkaAvailable { get; set; }
        //public bool IsGodownInsured { get; set; }
        public bool godownInsured { get; set; }
        public float DepositAmount { get; set; }
        public float godowndepositAmount { get; set; }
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
        public int BrokerDistrictId { get; set; }
        public int BrokerCityId { get; set; }
        public int BrokerPinCode { get; set; }
        public string BrokerDocumentPath { get; set; }
        //public string AggrementFromDate { get; set; }
        public string AgreementFromDate { get; set; }

        //public string AggrementToDate { get; set; }
        public string AgreementToDate { get; set; }

        //public float AggrementPeriodInMonth { get; set; }
        public float AgreementPeriodInMonth { get; set; }

        public string RentType { get; set; }
        public float RentAmountPerMonth { get; set; }
        public string RentPaymentDate { get; set; }
        public int Area { get; set; }
        public int carpetArea { get; set; }
        public int FrontSizeArea { get; set; }
        //public int BuidUpArea { get; set; }
        public int BuiltUpArea { get; set; }
        public string Structure { get; set; }
        public int StructureId { get; set; }
        public string Flooring { get; set; }
        public int FlooringId { get; set; }
        //public string OtherTaxesIfAny { get; set; }
        public string otherTaxes { get; set; }
        public float MaintenanceAmount { get; set; }
        public string MaintenanceRemark { get; set; }
        public string IncreaseTerm { get; set; }
        //public float IncreasePercentage { get; set; }
        public float incPercentage { get; set; }
        //public string GodownShutterDirection { get; set; }
        public string shutterDirectn { get; set; }
        //public string WashRoomLocation { get; set; }
        public string washroomLoc { get; set; }
        //public bool IsDrinkingWaterFacility { get; set; }

        public bool waterFacility { get; set; }
        //public bool IsTDSApplicable { get; set; }
        public bool tDSApplicatble { get; set; }
        public string ContractDocumentPath { get; set; }
        //public string ElectricityDetails { get; set; }
        //public int ElectricityDetailsId { get; set; }
        public int electricityDetails { get; set; }
        public string BillerName { get; set; }
        // public int BillerId { get; set; }
        public int billerNameId { get; set; }

        public string ConsumerNumber { get; set; }
        public string BUNumber { get; set; }
        public string MeterNumber { get; set; }
        public float FixCharges { get; set; }
        //public string ElectricityDocumentPath { get; set; }
        public string electricityBill { get; set; }
        public string AreaUnitOfMeasure { get; set; }
        public string FrontSizeUnitOfMeasure { get; set; }
        public string BuildUpUnitOfMeasure { get; set; }
        public bool IsDepositPaid { get; set; }
        public string DepositPaymentDate { get; set; }
        public string DepositVoucherNo { get; set; }
        public bool IsBrokeragePaid { get; set; }
        public string BrokeragePaymentDate { get; set; }
        public string BrokerageVoucherNo { get; set; }
        public bool IsFixChargesPaid { get; set; }
        public string FixChargesPaymentDate { get; set; }
        public string FixChargesVoucherNo { get; set; }
        public int AdminApprovalRoleId { get; set; }
        public string AdminApprovalName { get; set; }
        public string AdminApprovalDate { get; set; }
        public int StatusId { get; set; }
        public int replaceRoomType { get; set; }
        public string CashPaymentDetails { get; set; }
        public string godownImage { get; set; }

        public string GodownTransactionType { get; set; }
        public string RecoveryPerson1Name { get; set; }
        public string RecoveryPerson2Name { get; set; }
        //public float RatePerSqFtMtr { get; set; }
        public float Rate { get; set; }
        public string BillPaymentDate { get; set; }
        //public bool IsElectricityIncludedInRent { get; set; }
        public bool isIncludedInRent { get; set; }
        public float ParkingArea { get; set; }
        public string AdjustRentMonth { get; set; }
        public int GodownId { get; set; }

        public List<GodownOwnerDetailsAggregate> OwnerDetails { get; set; }
    }

    public class GodownOwnerDetailsAggregate : BaseEntity
    {
        public int BranchId { get; set; }
        public int GodownId { get; set; }
        public string GodownOwnerName { get; set; }
        public string CheckPaymentName { get; set; }
        // public long MobileNo { get; set; }
        public long mobile { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        // public string BankIFSCCode { get; set; }
        public string ifscCode { get; set; }
        //public string PanNo { get; set; }
        public string Pan { get; set; }
        // public string AadharCardNo { get; set; }
        public string aadhar { get; set; }
        public string EmailId { get; set; }
        public string OwnerAddress { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public int CityId { get; set; }
        //public long Pincode { get; set; }
        public long ownerPinCode { get; set; }
        public float RentPerPerson { get; set; }
        //public string OwnerDocumentPath { get; set; }
        public string ownerCheckFile { get; set; }
    }

    public class InsertPaymentStatusModel
    {
        public int Id { get; set; }

        public int NewbranchId { get; set; }
        public int BranchGodownId { get; set; }
        public string BranchName { get; set; }
        public string AgreementFromDate { get; set; }
        public string AgreementToDate { get; set; }
        public string EffectiveDate { get; set; }
        public string RoomType { get; set; }
        public string GodownOwnerName { get; set; } 
        public string GodownAddress { get; set; }
        public string RentAmount { get; set; }
        public string GSTAmount { get; set; }
        public string TDSAmount { get; set; }
        public string NetRentAmount { get; set; }

        public string RentType { get; set; }
        public string HoldOrReleaseAction { get; set; }
        public string Reason { get; set; }
        public string Date { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; } 
        public string City { get; set; }
        public string District { get; set; }
        public string State { get; set; }
         public string Remark { get; set; }
        public int RentMonth { get; set; }
        public string FinancialYear { get; set; }
        public string CreatedBy { get; set; }
        public string NetDepositAmount { get; set; }
        public string DepositAmount { get; set; }
        public string NumberOfDaysToPay { get; set; }
        public string TotalRentToPayForCurrentMonth { get; set; }
        public int GodownOwnerId { get; set; }
        public bool IsAdminApproved { get; set; }
        public int DepositId { get; set; }
        public string IsPartialPayment { get; set; }
        public int PartialPaymentAmount { get; set; }
        public int RemainingAmount { get; set; }

        public string Mode { get; set; } 
        public string IsExtraAmtApplicable { get; set; } 
        public string ExtraRent { get; set; }
        public string ExtraGst { get; set; }
        public string ExtraTds { get; set; }
        public string ExtraNetRentAmount { get; set; }
        public string ExtraRemark { get; set; }
        public string CurrentOrExtra { get; set; }



    }
}
