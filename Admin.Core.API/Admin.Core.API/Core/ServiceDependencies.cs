using Admin.Core.Application.Features.Admin.AcessClass;
using Admin.Core.Application.Features.Admin.Import;
using Admin.Core.Application.Features.Admin.Item;
using Admin.Core.Application.Features.Admin.MaterialReplacement;
using Admin.Core.Application.Features.ETrans;
using Admin.Core.Application.Features.ReferenceData;
using Admin.Core.Application.Features.Transaction.TDSPayment;
using Admin.Core.Application.Models.Transaction.AccountEffect;
using Admin.Core.Application.Services;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Repositories.Admin;
using Admin.Core.Log;        // contains DbLogger
using Infinity.Application.Features.Transaction.AccountEffect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Admin.Core.API.Core
{
    public static class ServiceDependencies
    {
        public static void Register(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddHttpClient();

            // FIX: use DbLogger instead of Logging
            services.AddTransient<ILog, DbLogger>();

            // Services
            services.AddTransient<IReferenceDataService, ReferenceDataService>();
            services.AddTransient<INotificationService, NotificationService>();
            services.AddTransient<EmailService>();
            services.AddTransient<TransactionErrorLogService>();
            services.AddTransient<WebTransService>();
            services.AddTransient<WebTransSyncService>();
            services.AddTransient<ScheduleTaskService>();
            services.AddTransient<UserService>();
            services.AddTransient<DashboardService>();
            services.AddTransient<BillBookingService>();
            services.AddTransient<BillPaymentService>();
            services.AddTransient<BranchExpenseService>();
            services.AddTransient<VoucherEntryService>();
            services.AddTransient<RequisitionService>();
            services.AddTransient<ItemService>();
            services.AddTransient<DispatchRequestService>();
            services.AddTransient<MaterialReplacementService>();
            services.AddTransient<FileService>();
            services.AddTransient<CaseIdService>();

            // Repositories
            services.AddTransient<AcessClassRepository>();

            // Data access
            services.AddTransient<IDataImportService, DataImportService>();
            services.AddTransient<ISqlServerDataAccess, SqlServerDataAccess>();
            services.AddTransient<IETransDataService, ETransDataService>();
            services.AddTransient<ITDSPaymentService, TDSPaymentService>();
            services.AddTransient<IAccountEffectService, AccountEffectService>();
            services.AddTransient<IAcessClassService, AcessClassService>();

            // DB connection
            services.AddSingleton<ISqlDbConnection, SqlDbConnection>();

            // Execution context
            services.AddTransient<IExecutionContext, UserExecutionContext>(provider =>
            {
                var httpContext = provider.GetRequiredService<IHttpContextAccessor>().HttpContext;
                return new UserExecutionContext(httpContext?.User);
            });
        }
    }
}
