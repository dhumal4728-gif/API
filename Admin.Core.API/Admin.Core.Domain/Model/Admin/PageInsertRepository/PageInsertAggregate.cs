using Admin.Core.Domain.Core;

namespace Admin.Core.Domain.Model.Admin.PageInsertRepository
{
    public class PageInsertAggregate : BaseEntity
    {
        public string Name { get; set; }
        public int ParentId { get; set; }
        public int MainParentId { get; set; }
        public int Sequence { get; set; }
        public string URL { get; set; }
        public string LoginFlag { get; set; }
        public string LinkFlag { get; set; }
        public string MainMenuId { get; set; }
        public string MenuFlag { get; set; }
        public bool IsForAdmin { get; set; }
        public bool IsForHR { get; set; }
        public bool IsForDvr { get; set; }
        public bool IsForContainer { get; set; }
        public bool IsForTruck { get; set; }
    }
}
