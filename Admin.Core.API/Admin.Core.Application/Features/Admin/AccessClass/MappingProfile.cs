using AutoMapper;
using Admin.Core.Application.Model.Admin;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.AcessClass
{
    class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Get
            CreateMap<AcessClassAggregate, AcessClassModel>()
                .ForMember(x => x.CreatedOn, opt => opt.MapFrom(c => c.CreatedOn != null ? c.CreatedOn.ToString("d/M/yyyy") : string.Empty))
                .ForMember(x => x.ModifiedOn, opt => opt.MapFrom(c => c.ModifiedOn != null ? c.ModifiedOn.ToString("d/M/yyyy") : string.Empty));

            //Add
            CreateMap<AcessClassModel, AcessClassAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
