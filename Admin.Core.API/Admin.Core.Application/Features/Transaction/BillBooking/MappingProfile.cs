using Admin.Core.Application.Models.Transaction.BillBooking;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Transaction.BillBooking
{
    public class MappingProfile : Profile
    {
        public MappingProfile() {

            CreateMap<CreateBillBookingModel, BillBookingAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                     .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<BillBookingDetailsModel, BillBookingDetails>();

            CreateMap<BillBookingCostTransactionModel, BillBookingCostTransaction>();

            CreateMap<UpdateBillBookingModel, BillBookingAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                   .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
            
            CreateMap<UpdateBillBookingDetailsModel, BillBookingDetails>();

            CreateMap<UpdateBillBookingCostTransactionModel, BillBookingCostTransaction>();
        }
    }
}
