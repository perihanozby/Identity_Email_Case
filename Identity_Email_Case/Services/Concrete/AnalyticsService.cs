using System.Globalization;
using Identity_Email_Case.Context;
using Identity_Email_Case.Entities;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels.Analytics;
using Microsoft.EntityFrameworkCore;

namespace Identity_Email_Case.Services.Concrete
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly EmailContext _context;


        public AnalyticsService(
            EmailContext context)
        {
            _context = context;
        }


        // ==========================================
        // GET DASHBOARD
        // ==========================================

        public async Task<AnalyticsDashboardViewModel?>
            GetDashboardAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            var user = await _context.Users

                .AsNoTracking()

                .Where(x => x.Id == userId)

                .Select(x => new
                {
                    x.Name,
                    x.Surname,
                    x.UserName
                })

                .FirstOrDefaultAsync();

            if (user == null)
            {
                return null;
            }

            var nowUtc = DateTime.UtcNow;

            var periodStart =
                nowUtc.Date.AddDays(-6);

            var periodEnd =
                nowUtc.Date.AddDays(1);


            var summary =
                await GetSummaryAsync(userId);


            var dailyActivity =
                await GetDailyActivityAsync(
                    userId,
                    periodStart,
                    periodEnd);


            var categories =
                await GetCategoryAnalyticsAsync(
                    userId);


            var fullName =
                $"{user.Name} {user.Surname}".Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                fullName =
                    user.UserName ?? "User";
            }


            return new AnalyticsDashboardViewModel
            {
                FullName = fullName,

                Summary = summary,

                DailyActivity = dailyActivity,

                Categories = categories,

                PeriodStart = periodStart,

                PeriodEnd = nowUtc.Date,

                GeneratedAtUtc = nowUtc
            };
        }


        // ==========================================
        // OWNED MESSAGE STATES
        // ==========================================

        private IQueryable<MessageUserState>
            GetOwnedStates(string userId)
        {
            return _context.MessageUserStates

                .AsNoTracking()

                .Where(x =>

                    x.UserId == userId &&

                    !x.IsPermanentlyDeleted &&

                    (
                        x.Message.SenderId == userId ||

                        x.Message.ReceiverId == userId
                    ));
        }


        // ==========================================
        // ACTIVE MESSAGE STATES
        // ==========================================

        private IQueryable<MessageUserState>
            GetActiveStates(string userId)
        {
            return GetOwnedStates(userId)

                .Where(x =>

                    !x.IsDeleted &&

                    !x.Message.IsDraft);
        }


        // ==========================================
        // SUMMARY STATISTICS
        // ==========================================

        private async Task<AnalyticsSummaryViewModel>
            GetSummaryAsync(string userId)
        {
            var result = await GetOwnedStates(userId)

                .GroupBy(x => 1)

                .Select(group =>
                    new AnalyticsSummaryViewModel
                    {
                        ReceivedCount = group.Count(x =>

                            !x.IsDeleted &&

                            !x.Message.IsDraft &&

                            x.Message.ReceiverId == userId),


                        SentCount = group.Count(x =>

                            !x.IsDeleted &&

                            !x.Message.IsDraft &&

                            x.Message.SenderId == userId),


                        ReadCount = group.Count(x =>

                            !x.IsDeleted &&

                            !x.Message.IsDraft &&

                            x.Message.ReceiverId == userId &&

                            x.IsRead),


                        UnreadCount = group.Count(x =>

                            !x.IsDeleted &&

                            !x.Message.IsDraft &&

                            x.Message.ReceiverId == userId &&

                            !x.IsRead),


                        StarredCount = group.Count(x =>

                            !x.IsDeleted &&

                            !x.Message.IsDraft &&

                            x.IsStarred),


                        DraftCount = group.Count(x =>

                            !x.IsDeleted &&

                            x.Message.IsDraft &&

                            x.Message.SenderId == userId),


                        TrashCount = group.Count(x =>

                            x.IsDeleted &&

                            !x.Message.IsDraft)
                    })

                .FirstOrDefaultAsync();


            return result ??
                new AnalyticsSummaryViewModel();
        }


        // ==========================================
        // LAST 7 DAYS MESSAGE ACTIVITY
        // ==========================================

        private async Task<
            List<DailyMessageActivityViewModel>>

            GetDailyActivityAsync(
                string userId,
                DateTime periodStart,
                DateTime periodEnd)
        {
            var groupedActivity =
                await GetActiveStates(userId)

                    .Where(x =>

                        x.Message.SendDate.HasValue &&

                        x.Message.SendDate.Value >=
                            periodStart &&

                        x.Message.SendDate.Value <
                            periodEnd)

                    .GroupBy(x =>
                        x.Message.SendDate!.Value.Date)

                    .Select(group => new
                    {
                        Date = group.Key,

                        ReceivedCount =
                            group.Count(x =>

                                x.Message.ReceiverId ==
                                    userId),

                        SentCount =
                            group.Count(x =>

                                x.Message.SenderId ==
                                    userId)
                    })

                    .OrderBy(x => x.Date)

                    .ToListAsync();


            var activityLookup =
                groupedActivity.ToDictionary(
                    x => x.Date);


            var dailyActivity =
                new List<DailyMessageActivityViewModel>();


            for (var date = periodStart.Date;

                 date < periodEnd;

                 date = date.AddDays(1))
            {
                activityLookup.TryGetValue(
                    date,
                    out var activity);


                dailyActivity.Add(
                    new DailyMessageActivityViewModel
                    {
                        Date = date,

                        DayLabel = date.ToString(
                            "ddd",
                            CultureInfo.InvariantCulture),

                        ReceivedCount =
                            activity?.ReceivedCount ?? 0,

                        SentCount =
                            activity?.SentCount ?? 0
                    });
            }


            return dailyActivity;
        }


        // ==========================================
        // CATEGORY DISTRIBUTION
        // ==========================================

        private async Task<
            List<CategoryAnalyticsViewModel>>

            GetCategoryAnalyticsAsync(
                string userId)
        {
            var categories = await _context.Categories

                .AsNoTracking()

                .OrderBy(x => x.CategoryId)

                .Select(category =>
                    new CategoryAnalyticsViewModel
                    {
                        CategoryId =
                            category.CategoryId,

                        CategoryName =
                            category.CategoryName,

                        Color =
                            category.Color,

                        MessageCount =
                            _context.MessageCategories

                                .Count(mc =>

                                    mc.CategoryId ==
                                        category.CategoryId &&

                                    mc.MessageUserState.UserId ==
                                        userId &&

                                    !mc.MessageUserState.IsDeleted &&

                                    !mc.MessageUserState
                                        .IsPermanentlyDeleted &&

                                    !mc.MessageUserState
                                        .Message.IsDraft &&

                                    (
                                        mc.MessageUserState
                                            .Message.SenderId ==
                                                userId ||

                                        mc.MessageUserState
                                            .Message.ReceiverId ==
                                                userId
                                    ))
                    })

                .ToListAsync();


            var totalAssignments =
                categories.Sum(
                    x => x.MessageCount);


            foreach (var category in categories)
            {
                category.Percentage =
                    totalAssignments == 0

                        ? 0

                        : Math.Round(
                            (double)category.MessageCount /
                            totalAssignments * 100,
                            1);
            }


            return categories;
        }
    }
}