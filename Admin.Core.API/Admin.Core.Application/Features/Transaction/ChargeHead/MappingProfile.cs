using Admin.Core.Application.Models.Transaction.ChargeHead;
using Admin.Core.Domain.Model.Transaction.ChargeHeadRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Transaction.ChargeHead
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateChargeHeadModel, ChargeHeadAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                     .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
