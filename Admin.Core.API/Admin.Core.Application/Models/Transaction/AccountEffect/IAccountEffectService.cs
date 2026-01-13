using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.AccountEffect;
using Admin.Core.Infrastructure.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Models.Transaction.AccountEffect
{
    public interface IAccountEffectService
    {
        Task<CommandResult> AddAccountEffect(List<AccountEffectModel> accountEffectList);
        Task<dynamic> GetAllTransactionDetails(int transactionId, string documentType);
        // Task UpdateWebTransSeriesNumber(string webTransVoucherId, string documentType, int transactionId);// For Etrance 31032024
        Task UpdateWebTransSeriesNumber(string documentType, int transactionId);
        Task UpdatePushedToWebTransStatus(int transactionId, SqlMode mode, DocumentType documentType);
        // Task<CommandResult> PushDataToWebtransAndAccountEffect(int transactionId, SqlMode mode, DocumentType transactionType, string executionType = "");// For Etrance 31032024
        Task<CommandResult> PushDataToWebtransAndAccountEffect(int transactionId, SqlMode mode, DocumentType transactionType);
        Task AddToEtrans(int transactionId, string mode, string transactionType);
    }
}
