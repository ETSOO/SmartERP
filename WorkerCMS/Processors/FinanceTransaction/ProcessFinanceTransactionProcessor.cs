using com.etsoo.MessageQueue;
using com.etsoo.Utils;
using Microsoft.EntityFrameworkCore;
using PlatformShared.CrmMessages;
using PlatformShared.CrmMessages.FinanceTransaction;
using PlatformShared.Database;

namespace WorkerCMS.Processors.FinanceTransaction
{
    /// <summary>
    /// Process finance account message processor
    /// 处理财务账户消息处理器
    /// </summary>
    public class ProcessFinanceTransactionProcessor : LogQueueProcessor<ProcessFinanceTransactionMessage>
    {
        private readonly IDbContextFactory<MyDbContext> _dbFactory;
        private readonly IDbContextFactory<LogDbContext> _logDbFactory;
        private readonly Debouncer<int> _debouncer;

        public ProcessFinanceTransactionProcessor(ILogger<ProcessFinanceTransactionProcessor> logger, IDbContextFactory<LogDbContext> logDbFactory, IDbContextFactory<MyDbContext> dbFactory)
            : base(logger, CrmJsonSerializerContext.Default.ProcessFinanceTransactionMessage, logDbFactory)
        {
            _dbFactory = dbFactory;
            _logDbFactory = logDbFactory;
            _debouncer = new Debouncer<int>(DebouncerActionAsync, TimeSpan.FromMinutes(3));
        }

        private async Task DebouncerActionAsync(int orgId, CancellationToken cancellationToken)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken);

            var (orderMonthlyReportEnabled, orderDailyReportHour, timeZone) = await ProcessorUtils.ReadReportSettingsAsync(db, orgId, cancellationToken);
            if (!orderMonthlyReportEnabled) return;

            await using var logDb = await _logDbFactory.CreateDbContextAsync(cancellationToken);

            if (orderDailyReportHour.HasValue)
            {
                // Daily report
                await ProcessorUtils.CreateOrderDailyReportAsync(db, logDb, orgId, orderDailyReportHour.Value, DateTimeOffset.UtcNow, timeZone, cancellationToken);
            }
            else
            {
                // Monthly report
                await ProcessorUtils.CreateOrderMonthlyReportAsync(db, logDb, orgId, 0, DateTimeOffset.UtcNow, timeZone, cancellationToken);
            }
        }

        protected override async Task ProcessMessageAsync(ProcessFinanceTransactionMessage message, MessageReceivedProperties properties, CancellationToken cancellationToken)
        {
            await base.ProcessMessageAsync(message, properties, cancellationToken);

            // Only consider the last item to avoid repeated processing
            if (!message.IsLast) return;

            // Organization id
            var orgId = message.Data.OrganizationId;
            if (!orgId.HasValue) return;

            if(message.OrderId.HasValue)
            {
                // Related with order payment, update debouncer
                _debouncer.Debounce(orgId.Value);
            }
        }

        ~ProcessFinanceTransactionProcessor()
        {
            _debouncer.Dispose();
        }
    }
}
