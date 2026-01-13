using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Admin.Core.Domain.Model.Transaction.BranchExpenseRepository;
using Admin.Core.Application.Models.Transaction.BranchExpense;

namespace Admin.Core.Application.Features.Transaction.BranchExpense
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<CreateBranchExpenseModel, BranchExpenseAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                         .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
            CreateMap<BranchExpenseDetailsModel, BranchExpenseDetails>();
            CreateMap<BranchExpenseCostTransactionModel, BranchExpenseCostTransaction>();


            CreateMap<UpdateBranchExpenseModel, BranchExpenseAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                         .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
            CreateMap<UpdateBranchExpenseDetailsModel, BranchExpenseDetails>();
            CreateMap<UpdateBranchExpenseCostTransactionModel, BranchExpenseCostTransaction>();


        }
    }
}
