using Admin.Core.Application.Models.Admin.MainGroup;
using Admin.Core.Domain.Model.Admin.MainGroupRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Admin.MainGroup
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateMainGroupModel, MainGroupAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                           .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateMainGroupModel, MainGroupAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                           .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
