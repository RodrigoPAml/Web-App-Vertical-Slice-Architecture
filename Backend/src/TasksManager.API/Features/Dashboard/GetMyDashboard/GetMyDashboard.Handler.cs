using MediatR;
using TasksManager.API.Services;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Dashboard.GetMyDashboard
{
    public class GetMyDashboardHandler(GetMyDashboardRepository repository, UserContext userContext)
        : IRequestHandler<GetMyDashboardQuery, Response<DashboardResponse>>
    {
        // Step names are free text, so "done" and "in progress" are recognized by the usual names (case-insensitive).
        private static readonly string[] DoneNames = ["done", "completed", "complete", "finished", "closed"];
        private static readonly string[] InProgressNames = ["in progress", "in-progress", "doing", "wip", "ongoing"];

        private const int ChartDays = 7;
        private const int MaxStepSlices = 5;
        private const int RecentCount = 5;

        public async Task<Response<DashboardResponse>> Handle(GetMyDashboardQuery request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser())
                return Response<DashboardResponse>.Error("Not allowed.", 403);

            var userId = userContext.UserId.Value;
            var isAdmin = await userContext.IsAdmin();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var firstDay = today.AddDays(-(ChartDays - 1));

            // Queries run one after the other: they share the same DbContext.
            var total = await repository.CountTasksAsync(userId, isAdmin, ct);
            var inProgress = await repository.CountInStepsAsync(userId, isAdmin, InProgressNames, ct);
            var done = await repository.CountInStepsAsync(userId, isAdmin, DoneNames, ct);
            var boards = await repository.CountBoardsAsync(userId, isAdmin, ct);
            var byStepName = await repository.GetCountByStepNameAsync(userId, isAdmin, ct);
            var doneDates = await repository.GetDoneUpdatedAtAsync(userId, isAdmin, DoneNames, firstDay.ToDateTime(TimeOnly.MinValue), ct);
            var byBoard = await repository.GetOpenCountByBoardAsync(userId, isAdmin, DoneNames, ct);
            var recent = await repository.GetRecentAsync(userId, isAdmin, RecentCount, ct);

            var doneByDay = doneDates.GroupBy(d => DateOnly.FromDateTime(d)).ToDictionary(g => g.Key, g => g.Count());

            return new DashboardResponse
            {
                Totals = new DashboardTotalsResponse { Total = total, InProgress = inProgress, Done = done, Boards = boards },
                ByStep = BuildStepSlices(byStepName),
                CompletedPerDay = Enumerable.Range(0, ChartDays)
                    .Select(i => firstDay.AddDays(i))
                    .Select(day => new DashboardDayResponse { Date = day, Value = doneByDay.GetValueOrDefault(day) })
                    .ToList(),
                ByBoard = byBoard,
                Recent = recent,
            };
        }

        /// <summary>Workflow order; past <see cref="MaxStepSlices"/> names, the smallest ones fold into "Other".</summary>
        private static List<DashboardSliceResponse> BuildStepSlices(List<(string Name, int Order, int Count)> rows)
        {
            var ordered = rows.OrderBy(r => r.Order).ThenBy(r => r.Name).ToList();
            if (ordered.Count <= MaxStepSlices + 1)
                return ordered.Select(r => new DashboardSliceResponse { Label = r.Name, Value = r.Count }).ToList();

            var kept = ordered.OrderByDescending(r => r.Count).ThenBy(r => r.Order).Take(MaxStepSlices).ToHashSet();
            var slices = ordered.Where(kept.Contains).Select(r => new DashboardSliceResponse { Label = r.Name, Value = r.Count }).ToList();
            slices.Add(new DashboardSliceResponse { Label = "Other", Value = ordered.Where(r => !kept.Contains(r)).Sum(r => r.Count) });
            return slices;
        }
    }
}
