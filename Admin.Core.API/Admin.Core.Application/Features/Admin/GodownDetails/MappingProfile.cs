using Admin.Core.Application.Models.Admin.GodownDetails;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.GodownDetails
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateGodownDetailsModel, GodownDetailAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<CreateGodownOwnerDetailsModel, GodownOwnerDetailsAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateGodownDetailsModel, GodownDetailAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateGodownOwnerDetailsModel, GodownOwnerDetailsAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

           
        }
    }
}
