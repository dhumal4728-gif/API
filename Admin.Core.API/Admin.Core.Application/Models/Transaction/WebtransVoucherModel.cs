using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Model.Transaction
{
    public class WebtransVoucherModel
    {
        public WebtransVoucherModel()
        {
            Details = new List<VoucherDetails>();
        }

        public Voucher Voucher { get; set; }
        public List<VoucherDetails> Details { get; set; }
    }

    public class Voucher
    {
        public int VoucherId { get; set; }
        public string Voucher_Date { get; set; }
        public string Remark { get; set; }
        public string Cheque_No { get; set; }
        public string Cheque_Date { get; set; }
        public string Branch_UniqueID { get; set; }
        public string Voucher_Type_UniqueID { get; set; }
        public string Branch { get; set; }
        public string DataStatus { get; set; }
        public string AccessKey { get; set; }
        public string Voucher_Type { get; set; }
        public string Infavour { get; set; }
        public string SeriesId { get; set; }
        public int ETransVoucherId { get; set; }
    }

    public class VoucherDetails
    {
        public VoucherDetails()
        {
            CostTransactions = new List<VoucherCostTransactions>();
        }

        public int VoucherDetailsId { get; set; }
        public int VoucherEntryId { get; set; }
        public double Amount { get; set; }
        public string Ledger { get; set; }
        public string Type { get; set; }
        public long LedgerUniqueId { get; set; }
        public int LedgerId { get; set; }
        public List<VoucherCostTransactions> CostTransactions { get; set; }
    }

    public class VoucherCostTransactions
    {
        public int VoucherEntryId { get; set; }
        public int VoucherDetailId { get; set; }
        public double Amount { get; set; }
        public string Cost_Center { get; set; }
        public string Cost_Center_UniqueID { get; set; }
        public string Type { get; set; }
        public int LedgerId { get; set; }
    }

    public class WebTransCommandResult
    {
        public string Result { get; set; }
        public string ErrorMsg { get; set; }
        public string StatusCode { get; set; }
        public List<dynamic> dataOutPacket { get; set; }
    }

    public class WebTransCostCenterModel
    {
        [JsonProperty("CostCenterUniqueId")]
        public long CostCenterId { get; set; }

        [JsonProperty("CostCenterName")]
        public string CostCenter { get; set; }

        [JsonProperty("CostCategoryUniqueID")]
        public long CostCategoryId { get; set; }
    }

    public class WebTransLedgerModel
    {
        [JsonProperty("LedgerUniqueId")]
        public long LedgerId { get; set; }

        [JsonProperty("LedgerName")]
        public string LedgerName { get; set; }

        [JsonProperty("Cost_Category_Unique_Id")]
        public long? CostCategoryId { get; set; }

        [JsonProperty("GroupUniqueId")]
        public long? MainGroupId { get; set; }

        [JsonProperty("GroupName")]
        public string MainGroupName { get; set; }

        [JsonProperty("SubGroupUniqueId")]
        public long? SubGroupId { get; set; }

        [JsonProperty("SubGroupName")]
        public string SubGroupName { get; set; }

        [JsonProperty("BillwiseBalance")]
        public bool BillWise { get; set; }

        [JsonProperty("CostCenterApplicable")]
        public bool IsCostCenterApplicable { get; set; }

        [JsonProperty("Status")]
        public string Status { get; set; }
    }

    public class WebTransCostCategoryModel
    {
        [JsonProperty("CategoryUniqueId")]
        public long CostCategoryId { get; set; }

        [JsonProperty("Category")]
        public string CostCategoryName { get; set; }
    }

    public class WebTransMainGroupModel
    {
        [JsonProperty("GroupUniqueId")]
        public long MainGroupId { get; set; }

        [JsonProperty("GroupName")]
        public string GroupName { get; set; }

        [JsonProperty("PNature")]
        public string Nature { get; set; }

        [JsonProperty("Posted")]
        public string Posted { get; set; }

        [JsonProperty("MainGroupUniqueId")]
        public string MainGroupUniqueId { get; set; }

        [JsonProperty("Buss_AccUniqueId")]
        public string BusinessAccUniqueId { get; set; }

        [JsonProperty("IsEdit")]
        public string IsEdit { get; set; }

        [JsonProperty("GroupReference")]
        public string GroupReference { get; set; }
    }

    public class WebTransSubGroupModel
    {
        [JsonProperty("GroupUniqueId")]
        public long SubGroupId { get; set; }

        [JsonProperty("GroupName")]
        public string SubGroupName { get; set; }

        [JsonProperty("PNature")]
        public string Nature { get; set; }

        [JsonProperty("Posted")]
        public string Posted { get; set; }

        [JsonProperty("MainGroupUniqueId")]
        public string MainGroupUniqueId { get; set; }

        [JsonProperty("Buss_AccUniqueId")]
        public string BusinessAccUniqueId { get; set; }

        [JsonProperty("IsEdit")]
        public string IsEdit { get; set; }

        [JsonProperty("GroupReference")]
        public string GroupReference { get; set; }
    }   

    public class WebTransBranchModel
    {
        [JsonProperty("UniqueId")]
        public long BranchId { get; set; }

        [JsonProperty("Branch_Code")]
        public string BranchCode { get; set; }

        [JsonProperty("Branch_Name")]
        public string BranchName { get; set; }

        [JsonProperty("Branch_Address")]
        public string BranchAddress { get; set; }

        [JsonProperty("Branch_MailID")]
        public string BranchEmail { get; set; }

        [JsonProperty("LedgerUniqueId")]
        public long LedgerId { get; set; }

        [JsonProperty("Controlling_Area_Name")]
        public string ControllingArea { get; set; }

        [JsonProperty("Branch_Type")]
        public string BranchType { get; set; }

        [JsonProperty("Type")]
        public string Type { get; set; }

        [JsonProperty("Status")]
        public string Status { get; set; }
    }

    public class WebTransLedgerToCostCategoryModel
    {
        [JsonProperty("LedgerUniqueId")]
        public long LedgerId { get; set; }
        [JsonProperty("CostCategoryUniqueId")]
        public long CostCategoryId { get; set; }
    }

    public class WebTransCostCategoryToCostCenterModel
    {
        [JsonProperty("CostCategoryUniqueId")]
        public long CostCategoryId { get; set; }
        [JsonProperty("CostCenterUniqueId")]
        public long CostCenterId { get; set; }
    }

    public class WebTransViewModel
    {
        public WebTransViewModel()
        {
            Ledgers = new List<WebTransLedgerModel>();
            MainGroup = new List<WebTransMainGroupModel>();
            SubGroup = new List<WebTransSubGroupModel>();
            CostCenter = new List<WebTransCostCenterModel>();
            CostCategory = new List<WebTransCostCategoryModel>();
            Branches = new List<WebTransBranchModel>();
        }

        public List<WebTransLedgerModel> Ledgers { get; set; }
        public List<WebTransMainGroupModel> MainGroup { get; set; }
        public List<WebTransSubGroupModel> SubGroup { get; set; }
        public List<WebTransCostCenterModel> CostCenter { get; set; }
        public List<WebTransCostCategoryModel> CostCategory { get; set; }
        public List<WebTransLedgerToCostCategoryModel> LedgerToCostCategory { get; set; }
        public List<WebTransCostCategoryToCostCenterModel> CostCategoryToCostCenter { get; set; }
        public List<WebTransBranchModel> Branches { get; set; }
    }
}
