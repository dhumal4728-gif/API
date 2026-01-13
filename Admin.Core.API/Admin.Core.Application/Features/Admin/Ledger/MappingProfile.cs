using Admin.Core.Application.Models.Admin.Ledger;
using Admin.Core.Domain.Model.Admin.LedgerRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.Ledger
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateLedgerModel, LedgerAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                           .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateLedgerModel, LedgerAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                           .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
