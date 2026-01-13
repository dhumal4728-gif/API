using Admin.Core.Application.Models.Transaction.AccountEffect;
using Admin.Core.Domain.Model.Transaction.AccountEffectRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Transaction.AccountEffect
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateAccountEffectModel, AccountEffectAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                         .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
            CreateMap<CreateAccountEffectCostTransaction, AccountEffectCostTransactionAggregate>();
        }
    }
}
