namespace Admin.Core.Application.Models.Admin.GoodsReceived
{
    public class CreateUniqueAssetCodeModel
    {
        public int Id { get; set; }
        public string UniqueAssetCode { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int ItemId { get; set; }
        public string ItemCode { get; set; }
        public long TotalQty { get; set; }
        public long ReceivedQty { get; set; }
        public long ShortQty { get; set; }
        public long DamagedQty { get; set; }
        public string SerialNo { get; set; }
        public bool IsUnderWarranty { get; set; }
        public string WarrantyFromDate { get; set; }
        public string WarrantyToDate { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public int ItemCount { get; set; }
        public string FinancialYear { get; set; }
        public string AdditionalInfo { get; set; }
    }
}
