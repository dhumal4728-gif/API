using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.ImportRepository
{
    public interface IDataImportRepository
    {
        //[Obsolete("This is the older version of import API using OLE Db Connection which is not used anymore")]
        //Task ImportData(ImportAggregate import);
        Task ImportDataV2(ImportAggregate import, string type);
        Task ImportWebTransData(ImportAggregate import);
    }
}
