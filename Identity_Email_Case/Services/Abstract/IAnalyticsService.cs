using Identity_Email_Case.ViewModels.Analytics;

namespace Identity_Email_Case.Services.Abstract
{
    public interface IAnalyticsService
    {
        Task<AnalyticsDashboardViewModel?>
            GetDashboardAsync(string userId);
    }
}