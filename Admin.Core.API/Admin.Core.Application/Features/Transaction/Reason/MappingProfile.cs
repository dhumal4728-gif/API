using Admin.Core.Application.Models.Transaction.Reason;
using Admin.Core.Domain.Model.Transaction.ReasonRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Transaction.Reason
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateReasonModel, ReasonAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                               .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}