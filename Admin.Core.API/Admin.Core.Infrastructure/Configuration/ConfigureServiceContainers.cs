using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Domain.Model.Admin.AreaRepository;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using Admin.Core.Domain.Model.Admin.BranchStockRepository;
using Admin.Core.Domain.Model.Admin.BranchUsersRepository;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using Admin.Core.Domain.Model.Admin.DispatchRepository;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using Admin.Core.Domain.Model.Admin.GoodsReceivedRepository;
using Admin.Core.Domain.Model.Admin.ImportRepository;
using Admin.Core.Domain.Model.Admin.ItemRepository;
using Admin.Core.Domain.Model.Admin.LedgerRepository;
using Admin.Core.Domain.Model.Admin.MainGroupRepository;
using Admin.Core.Domain.Model.Admin.MaterialRepairRepository;
using Admin.Core.Domain.Model.Admin.PageInsertRepository;
using Admin.Core.Domain.Model.Admin.PurchaseOrder;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using Admin.Core.Domain.Model.Admin.UserApprovalRepository;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using Admin.Core.Domain.Model.Transaction.AccountEffectRepository;
using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
using Admin.Core.Domain.Model.Transaction.BranchCostBudgetRepository;
using Admin.Core.Domain.Model.Transaction.BranchExpenseRepository;
using Admin.Core.Domain.Model.Transaction.CaseIdRepository;
using Admin.Core.Domain.Model.Transaction.ChargeHeadRepository;
using Admin.Core.Domain.Model.Transaction.CostCategoryRepository;
using Admin.Core.Domain.Model.Transaction.ReasonRepository;
using Admin.Core.Domain.Model.Transaction.TDSRepository;
using Admin.Core.Domain.Model.Transaction.VoucherEntryRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Repositories.Admin;
using Admin.Core.Infrastructure.Repositories.Transaction;
using Microsoft.Extensions.DependencyInjection;

namespace Admin.Core.Infrastructure.Configuration
{
    public static class ConfigureServiceContainers
    {
        public static void AddTransientServices(this IServiceCollection services)
        {
            services.AddTransient<IDbConnectionString, DbConnectionString>();
            services.AddTransient<IBranchRepository, BranchRepository>();
            services.AddTransient<IVendorRepository, VendorRepository>();
            services.AddTransient<IPurchaseOrderRepository, PurchaseOrderRepository>();
            services.AddTransient<IGodownDetailRepository, GodownDetailsRepository>();
            services.AddTransient<IContactRepository, ContactRepository>();
            services.AddTransient<IItemRepository, ItemRepository>();
            services.AddTransient<ILedgerRepository, LedgerRepository>();
            services.AddTransient<ISubGroupRepository, SubGroupRepository>();
            services.AddTransient<IMainGroupRepository, MainGroupRepository>();
            services.AddTransient<IQuotationRepository, QuotationRepository>();
            services.AddTransient<ICategorySubCategoryRepository, CategorySubCategoryRepository>();
            services.AddTransient<IRequisitionRepository, RequisitionRepository>();
            services.AddTransient<IPageInsertRepository, PageInsertRepository>();
            services.AddTransient<IUserBranchAssignRepository, UserBranchAssignRepository>();
            services.AddTransient<IGoodsReceivedRepository, GoodsReceivedRepository>();
            services.AddTransient<IDispatchRequestRepository, DispatchRequestRepository>();
            services.AddTransient<IUserApprovalRepository, UserApprovalRepository>();
            services.AddTransient<IAreaRepository, AreaRepository>();
            services.AddTransient<IDataImportRepository, DataImportRepository>();
            services.AddTransient<IMaterialRepairScrapRepository, MaterialRepairScrapRepository>();
            services.AddTransient<IChargeHeadRepository, ChargeHeadRepository>();
            services.AddTransient<IBranchCostBudgetRepository, BranchCostBudgetRepository>();
            services.AddTransient<IReasonRepository, ReasonRepository>();
            services.AddTransient<ICostCategoryRepository, CostCategoryRepository>();
            services.AddTransient<IVoucherEntryRepository, VoucherEntryRepository>();
            services.AddTransient<IBillBookingRepository, BillBookingRepository>();
            services.AddTransient<IBranchExpenseRepository, BranchExpenseRepository>();
            services.AddTransient<IBillPaymentRepository, BillPaymentRepository>();
            services.AddTransient<ITDSPaymentRepository, TDSPaymentRepository>(); 
            services.AddTransient<IAccountEffectRepository, AccountEffectRepository>();
            services.AddTransient<IBranchUsersRepository, BranchUsersRepository>();
            services.AddTransient<IBranchStockRepository, BranchStockRepository>();
            services.AddTransient<IAcessClassRepositroy, AcessClassRepository>();
            services.AddTransient<ICaseIdRepository, CaseIdRepository>();
        }
    }
}
