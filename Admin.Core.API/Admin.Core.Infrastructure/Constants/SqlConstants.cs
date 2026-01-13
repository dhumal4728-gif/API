using System.Text;

namespace Admin.Core.Infrastructure.Constants
{
    public static class SqlConstants
    {
        public static class Branch
        {
            public const string SP_BranchMaster = "dbo.Usp_BranchMaster";
            public const string SP_BranchStockMaster = "dbo.usp_BranchStockMaster";
            public const string SP_NewBranchMaster = "dbo.usp_NewBranchMaster";
            public const string SP_NewBranchApproval = "dbo.usp_NewBranchApproval";

            public const string SP_NewBranchEmployeeMaster = "dbo.usp_NewBranchEmployeeMaster";
            public const string SP_BranchUsersMaster = "dbo.usp_BranchUsersMaster";
            public const string SP_BranchPhysicalStockMaster = "dbo.usp_BranchPhysicalStockMaster";
        }

        public static class User
        {
            public const string SP_CheckUserLogin = "dbo.CheckUserLogin";
            public const string SP_ResetUserPassword = "dbo.usp_ResetUserPassword";
        }

        public static class Godown
        {
            public const string SP_GodownMaster = "dbo.usp_GodownMaster";
            public const string SP_AdminGodownDetailMaster = "dbo.usp_AdminGodownDetailMaster";
            public const string SP_BranchGodownDetailMaster = "dbo.usp_BranchGodownDetailMaster";
            public const string SP_AddAdminOwnerDetails = "dbo.usp_AddAdminOwnerDetails";
            public const string SP_InsertGodownRentPaymentStatusMaster = "InsertGodownRentPaymentStatusMaster";
            public const string SP_InsertGodownAccountRentPaymentDoneStatusMaster = "InsertGodownAccountRentPaymentDoneStatusMaster";
            public const string SP_BranchGodownHoldOrReleasePaymentMaster = "usp_BranchGodownHoldOrReleasePaymentMaster";



        }

        public static class Contact
        {
            public const string SP_ContactMaster = "dbo.usp_ContactMaster";
            public const string SP_MenuAssign = "dbo.usp_MenuAssign";
            public const string SP_GetUpdatedContactData = "dbo.usp_HR_GetUpdatedContactData";
            public const string SP_UserActivityMaster = "dbo.usp_UserActivityMaster";
            public const string SP_HR_JoiningFormalitiesMaster = "dbo.usp_HR_JoiningFormalitiesMaster";
            public const string SP_AddEmployeeCategory = "dbo.usp_AddEmployeeCategory";
        }

        public static class Common
        {
            public const string SP_GetReferenceDataValues = "dbo.usp_GetReferenceDataValues";
            public const string SP_GetReferenceFinancialYear = "dbo.usp_GetReferenceFinancialYear";
            public const string SP_GetDataForEmailContent = "dbo.usp_GetDataForEmailContent";
            public const string SP_AddEmailAknowledgementDetails = "dbo.usp_AddEmailAknowledgementDetails";
            public const string SP_GetUserAssignBranchList = "dbo.usp_UserLoginBranchAcess";
            public const string SP_GetRoleWiseMenuDetails = "dbo.usp_GetRoleWiseMenuDetails";
        }



        public static class Vendor
        {
            public const string SP_VendorMaster = "dbo.usp_VendorMaster";
            public const string SP_GetVendorById = "dbo.usp_GetVendorById";
            public const string SP_Get_Vendor_Attachment = "dbo.usp_GetVendorAttachmentMaster";
            public const string SP_VendorAttachmentMaster = "dbo.usp_VendorAttachmentMaster";
            public const string SP_GetLedgerListForVendor = "dbo.usp_GetLedgerListForAdminVendor";
            public const string SP_GetVendorTypeForAdmin = "dbo.GetVendorTypeListForAdmin";

        }

        public static class Purchase
        {
            public const string SP_AddPurchaseOrder = "dbo.usp_AddPurchaseOrder";
            public const string SP_AddPurchaseOrderItems = "dbo.usp_AddPurchaseOrderItems";
            public const string SP_PurchaseOrderMaster = "dbo.usp_PurchaseOrderMaster";
            public const string SP_PurchaseOrderApproval = "dbo.usp_PurchaseOrderApproval";
        }

        public static class Item
        {
            public const string SP_ItemMaster = "dbo.usp_ItemMaster";
            public const string SP_DesignationRoleMappingMaster = "dbo.usp_DesignationRoleMappingMaster";
        }

        public static class Legder
        {
            public const string SP_LedgerMaster = "dbo.usp_LedgerMaster";
            public const string SP_LedgerNameList = "dbo.usp_LedgerNameList";
        }

        public static class MainGroup
        {
            public const string SP_MainGroupMaster = "dbo.usp_MainGroupMaster";
            public const string SP_SubGroup1Master = "dbo.usp_SubGroup1Master";
            public const string SP_SubGroup2Master = "dbo.usp_SubGroup2Master";
        }

        public static class Category
        {
            public const string SP_CategoryMaster = "dbo.usp_CategoryMaster";
            public const string SP_SubCategoryMaster = "dbo.usp_SubcategoryMaster";
        }

        public static class Quotation
        {
            public const string SP_AddQuotation = "dbo.usp_AddQuotation";
            public const string SP_AddQuotationItems = "dbo.usp_AddQuotationItems";
            public const string SP_QuotationMaster = "dbo.usp_QuotationMaster";
        }

        public static class Requisition
        {
            public const string SP_AddRequisition = "dbo.usp_AddRequisition";
            public const string SP_AddRequisitionItems = "dbo.usp_AddRequisitionItems";
            public const string SP_RequisitionMaster = "dbo.usp_RequisitionMaster";
            public const string SP_RequisitionMasterApproval = "dbo.usp_RequisitionMasterApproval";
            public const string SP_NewBranchAddRequisition = "dbo.usp_AddNewBranchRequisition";
            public const string SP_NewBranchAddRequisitionItems = "dbo.usp_AddNewBranchRequisitionItems";
            public const string SP_GetRequisitionStatus = "dbo.usp_GetRequisitionStatus";
            public const string SP_GetEmployeeDetailsForIdCardRequest = "dbo.usp_GetEmployeeDetailsForIdCardRequest";
        }
        public static class Menu
        {
            public const string SP_MenuDetails = "dbo.usp_MenuDetails";
        }

        public static class RentClosure
        {
            public const string SP_AddRentClosure = "dbo.usp_AddRentClosure";
        }

        public static class AcessClass
        {
            public const string SP_AcessClassMaster = "dbo.usp_AcessClass";
            public const string SP_UserwsieAcessClassMaster = "dbo.usp_UserwiseAcessClass";
            public const string SP_UserLoginBranchAcess = "dbo.usp_UserLoginBranchAcess";
            public const string SP_AccessClasswiseDetails = "dbo.usp_AccessClasswiseDetails";
            public const string SP_AccessClassLink = "dbo.usp_AccessClassLink";
            public const string SP_RemoveMenuAssignAccessClass = "dbo.usp_RemoveMenuAssignAccessClass";
            public const string SP_AssignMenuDetailsToUser = "dbo.usp_AssignMenuDetailsToUser";
            public const string SP_GetSearchedActiveContactList = "usp_GetSearchedActiveContactList";
            public const string SP_AddUpdateMenuToUser = "usp_AddUpdateMenuToUser";
        }

        public static class GoodReceived
        {
            public const string SP_AddMaterialReceived = "dbo.usp_AddMaterialReceived";
            public const string SP_AddMaterialReceivedItems = "dbo.usp_AddMaterialReceivedItems";
            public const string SP_MaterialReceivedMaster = "dbo.usp_MaterialReceivedMaster";
            public const string SP_GenerateUniqueAssetCode = "dbo.usp_GenerateUniqueAssetCode";
        }

        public static class DispatchRequest
        {
            public const string SP_DispatchRequestApproval = "dbo.usp_DispatchRequestApproval";
            public const string SP_AddDispatchRequest = "dbo.usp_AddDispatchRequest";
            public const string SP_AddDispatchRequestItems = "dbo.usp_AddDispatchRequestItems";
            public const string SP_DispatchRequestMaster = "dbo.usp_DispatchRequestMaster";
            public const string SP_UpdateDispatchRequestStatus = "dbo.usp_UpdateDispatchRequestStatus";
            public const string SP_UniqueAssetCodeMaster = "dbo.usp_UniqueAssetCodeMaster";
        }

        public static class UserApproval
        {
            public const string SP_ApprovalMaster = "dbo.usp_ApprovalMaster";
            public const string SP_EmployeeSizingInfo = "dbo.usp_EmployeeSizingInfo";
        }

        public static class Area
        {
            public const string SP_AreaMaster = "dbo.usp_AreaMaster";
        }

        public static class MaterialReplacement
        {
            public const string SP_GetBranchGoodsForReplacement = "dbo.usp_GetBranchGoodsForReplacement";
            public const string SP_MaterialReplacementApproval = "dbo.usp_MaterialReplacementApproval";
            public const string SP_UpdateMaterialScrapStatus = "dbo.usp_UpdateMaterialScrapStatus";
        }

        public static string GetConsumtionTableSql()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("SELECT LTRIM(RTRIM(BranchCode)) AS BranchCode, LTRIM(RTRIM(DocumentCount)) AS DocumentCount, LTRIM(RTRIM(ItemCode)) AS ItemCode, LTRIM(RTRIM(DocumentType)) AS DocumentType, LTRIM(RTRIM(ConsumptionDate)) AS ConsumptionDate FROM ");
            return stringBuilder.ToString();
        }

        public static class Reporting
        {
            public const string SP_GetMonthlyConsumptionReport = "dbo.usp_GetMonthlyConsumptionReport";
            public const string SP_CleanDataForMigration = "dbo.usp_CleanDataForMigration";
            public const string SP_UpdateBranchStockConsumption = "dbo.usp_UpdateBranchStockConsumption";
            public const string SP_GetMaterialReceivedPendingList = "dbo.usp_GetMaterialReceivedPendingList";
            public const string SP_GetInwardOutwardReport = "dbo.usp_GetInwardOutwardReport";
            public const string SP_GetItemwisePOReport = "dbo.usp_GetItemwisePOReport";
            public const string SP_GetBranchInwardOutwardReport = "dbo.usp_GetBranchInwardOutwardReport";
            public const string SP_GetIndividualAssetAllocationReport = "dbo.usp_GetIndividualAssetAllocationReport";
            public const string SP_UserActivityMaster = "dbo.usp_UserActivityMaster";
            public const string SP_Transaction_GetBranchExpenseAllDataReport = "dbo.usp_Transaction_GetAllBranchExpenseReport";
            public const string SP_Transaction_GetLedgerReport = "dbo.usp_Transaction_GetLedgerReport";
            public const string SP_UpdateBranchGCCount = "dbo.usp_UpdateBranchGCCount";
            public const string SP_GetActualPOReport = "dbo.usp_GetActualPOReport";
            public const string SP_GetGodownBookingRentPaymentStatusReport = "dbo.GetGodownBookingRentPaymentStatusReport";
            public const string SP_GetDepositReport = "dbo.GetDepositReport";

            public const string SP_NewBranchGodownRequestStatusReport = "dbo.usp_NewBranchGodownRequestStatusReport";
            public const string SP_BranchGodownDetailReport = "dbo.usp_GetBranchGodownDetailReport";
            public const string SP_GetStoreReplacementReport = "dbo.usp_GetStoreReplacementReport";
            public const string SP_GetActualPoMrnReport = "dbo.usp_GetActualPoMrnReport";

        }

        public static class Dashboard
        {
            public const string SP_GetDataForAdminDashboard = "dbo.usp_GetDataForAdminDashboard";
        }

        public static class MaterialRepairScrap
        {
            public const string SP_AddMaterialRepairsScrap = "dbo.usp_AddMaterialRepairsScrap";
            public const string SP_AddMaterialRepairScrapItems = "usp_AddMaterialRepairScrapItems";
            public const string SP_MaterialRepairScrapMaster = "dbo.usp_MaterialRepairScrapMaster";
        }

        public static class Transaction
        {
            public const string SP_AddChargeHeadMaster = "dbo.usp_AddChargeHeadMaster";
            public const string SP_ChargeHeadList = "dbo.usp_ChargeHeadList";

            public const string SP_AddBranchCostBudgetMaster = "dbo.usp_AddBranchCostBudgetMaster";
            public const string SP_BranchCostBudgetList = "dbo.usp_BranchCostBudgetList";

            public const string SP_ReasonMaster = "dbo.usp_ReasonMaster";
            public const string SP_CostCategory = "dbo.usp_CostCategory";

            public const string SP_AddVoucherEntryMaster = "dbo.usp_AddVoucherEntryMaster";
            public const string SP_AddVoucherEntryDetails = "dbo.usp_AddVoucherEntryDetails";
            public const string SP_VoucherEntryMaster = "dbo.usp_VoucherEntryMaster";
            public const string SP_VoucherCostTransaction = "dbo.usp_AddVoucherCostTransaction";

            public const string SP_AddBillBookingMaster = "dbo.usp_AddBillBookingMaster";
            public const string SP_AddBillBookingDetail = "dbo.usp_AddBillBookingDetail";
            public const string SP_AddBillBookingCostTransaction = "dbo.usp_AddBillBookingCostTransaction";
            public const string SP_BillBookingMaster = "dbo.usp_BillBookingMaster";

            public const string SP_AddBranchExpenseMaster = "dbo.usp_AddBranchExpenseMaster";
            public const string SP_AddBranchExpenseDetails = "dbo.usp_AddBranchExpenseDetails";
            public const string SP_AddBranchExpenseCostTransaction = "dbo.usp_AddBranchExpenseCostTransaction";
            public const string SP_BranchExpenseMaster = "dbo.usp_BranchExpenseMaster";
            public const string SP_BranchExpenseStatusHandle = "dbo.usp_BranchExpenseStatusHandle";

            public const string SP_AddBillPayment = "dbo.usp_AddBillPayment";
            public const string SP_AddBillPaymentDetail = "dbo.usp_AddBillPaymentDetail";
            public const string SP_AddBillPaymentCostTransaction = "dbo.usp_AddBillPaymentCostTransaction";
            public const string SP_BillPaymentMaster = "dbo.usp_BillPaymentMaster";
            public const string SP_AddTDSPayment = "dbo.usp_AddTDSPayment";
            public const string SP_TDSPaymentMaster = "dbo.usp_TDSPaymentMaster";

            public const string SP_GetDataForPushingRecordToWebTrans = "dbo.usp_GetDataForPushingRecordToWebTrans";
            public const string SP_AddAccountEffect = "dbo.usp_AddAccountEffectMaster";
            public const string SP_AccountEffectMaster = "dbo.usp_AccountEffectMaster";

            public const string SP_SaveTransactionLogDetails = "dbo.usp_SaveTransactionLogDetails";
            public const string SP_SyncWebTransData = "dbo.usp_SyncWebTransData";
            public const string SP_UpdateTransactionWebTransStatus = "dbo.usp_UpdateTransactionWebTransStatus";

            public const string SP_AddToETrans = "dbo.usp_AddToETrans";

            public const string SP_CaseIdMaster = "dbo.usp_CaseIdMaster";
        }

        public static class CommonErrorMessage
        {
            public const string AccountEffectError = "Data pushed to WebTrans but there was some error while saving data to account effect.";
            public const string WebtranseError = "There was some error while pushing data to WebTrans";
            public const string GetAccountEffectError = "There was some error while populating data for account effect";
            public const string WebtransSeriesIdError = "Data saved to system but not pushed to web trans as series was 0. Try repushing the entry by contacting DCS Team";
            public const string BranchExpenseDetailsError = "There was some issue while saving data, this may be because of browser history. Try clearing your browser history and try again.";
        }

        public static class ETransReference
        {
            public const string SP_GetLedgerForAdmin = "dbo.usp_GetReferenceLedgerForAdmin";
            public const string SP_GetLedgerMaster = "dbo.usp_LedgerMaster";
            public const string SP_GetLedgerMasterForBranch = "dbo.usp_GetLedgerListForBranch";
            public const string SP_GetLedgerMasterForVendor = "dbo.usp_GetLedgerListForVendor";
            public const string SP_EtransLedgerNameList = "dbo.usp_EtransLedgerNameList";

        }
    }
}
