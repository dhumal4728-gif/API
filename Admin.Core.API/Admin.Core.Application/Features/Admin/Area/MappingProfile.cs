using Admin.Core.Application.Models.Admin.Area;
using Admin.Core.Domain.Model.Admin.AreaRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Admin.Area
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateAreaModel, AreaAggregate>();
            CreateMap<UpdateAreaModel, AreaAggregate>();
        }
    }
}
