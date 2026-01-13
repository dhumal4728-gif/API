using Admin.Core.Application.Models.Transaction.BillPayment;
using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Transaction.BillPayment
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateBillPaymentModel, BillPaymentAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                     .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap <BillPaymentDetailsModel, BillPaymentDetails>();

            CreateMap <BillPaymentCostTransactionModel, BillPaymentCostTransaction>();
        }
    }
}
