using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Domain.Core
{
    public class Pagination
    {
        public int PageNumber { get; set; }
        public int RowsPerPage { get; set; }
        public string SearchText { get; set; }
        public string SortDirection { get; set; }
        public string SortProperty { get; set; }
        public int LoginBranchId { get; set; }
        public string FinancialYear { get; set; }
        public string CreatedBy { get; set; }
        public bool IsAdminRole { get; set; }
        public int LoginId { get; set; }
        public int AdminRoleId { get; set; }
        public int CurrentPage { get; set; }
        public int PerPage { get; set; }
        public bool IsPOPaging { get; set; }
        public string userRoleIds { get; set; }
        public int ApprovalOfficerId { get; set; }
        public string RoleId { get; set; }
        public int CaseIdType { get; set; }
        public int StatusId { get; set; }

    }

    public class MasterPagination
    {
        public string Mode { get; set; }
        public int DisplayStart { get; set; }
        public int LoginBranchId { get; set; } 
        public int DisplayLength { get; set; }
        public string Search { get; set; }
        public string SortDir { get; set; }
        public string SortCol { get; set; }

    }


    public class GridViewConfig
    {
        public string FieldName { get; set; }
        public string FieldProperty { get; set; }
        public int ColumnWidth { get; set; }
        public string RequestUrl { get; set; }
        public int RowsPerPage { get; set; }
        public string DocumentType { get; set; }
        public int DocumentId { get; set; }
        public string RequestType { get; set; }
    }
}
