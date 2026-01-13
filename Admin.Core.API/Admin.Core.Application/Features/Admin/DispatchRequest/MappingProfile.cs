using Admin.Core.Application.Models.Admin.DispatchRequest;
using Admin.Core.Domain.Model.Admin.DispatchRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.DispatchRequest
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Add
            CreateMap<CreateDispatchRequestModel, DispatchRequestAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<CreateDispatchRequestItemModel, DispatchRequestItem>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
