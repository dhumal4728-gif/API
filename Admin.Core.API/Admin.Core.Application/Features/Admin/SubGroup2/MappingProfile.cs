using Admin.Core.Application.Models.Admin.SubGroup;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.SubGroup2
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateSubGroup2Model, SubGroup2Aggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                         .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateSubGroup2Model, SubGroup2Aggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                         .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
