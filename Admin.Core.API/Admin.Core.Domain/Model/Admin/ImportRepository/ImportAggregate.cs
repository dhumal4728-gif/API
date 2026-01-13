using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.ImportRepository
{
    public class ImportAggregate
    {
        public string FileName { get; set; }
        public Dictionary<string, object> ImportColumns { get; set; }
        public string BulkImportTableName { get; set; }
        public int BulkImportTimeOut { get; set; }
        public DataTable ImportData { get; set; }
    }
}
