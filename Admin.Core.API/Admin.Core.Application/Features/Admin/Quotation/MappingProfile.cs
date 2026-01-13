using Admin.Core.Application.Models.Admin.Quotation;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.Quotation
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateQuotationModel, QuotationAggregate>();
            CreateMap<CreateQuotationItemModel, QuotationItems>();

            CreateMap<UpdateQuotationModel, QuotationAggregate>();
            CreateMap<UpdateQuotationItemModel, QuotationItems>();
        }
    }
}
