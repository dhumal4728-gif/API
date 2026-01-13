using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.MaterialRepairRepository
{
    public interface IMaterialRepairScrapRepository
    {
        Task SaveMaterialRepairScrap(MaterialRepairScrapAggregate model);
        Task UpdateMaterialRepairScrap(MaterialRepairScrapAggregate model);
    }
}
