using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Transaction.TDSPayment;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Transaction.TDSPayment
{
    public interface ITDSPaymentService
    {
        Task<CommandResult> AddTDSPayment(TDSPaymentModel tdsPayment);
        Task<CommandResult> GetTDSPaymentDetails(string billBookingNo);
        //Task<CommandResult> GetTDSPaymentSelectedList(int tdsId);

        Task<dynamic> GetPageTDSPaymentDetailsList(int CurrentPage, int PerPage, string SearchText);
    }
}
