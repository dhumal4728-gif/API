using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Admin.Core.Application.Models.Transaction.BranchCostBudget;
using Admin.Core.Domain.Model.Transaction.BranchCostBudgetRepository;

namespace Admin.Core.Application.Features.Transaction.BranchCostBudget
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateBranchCostBudgetModel, BranchCostBudgetAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                               .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
