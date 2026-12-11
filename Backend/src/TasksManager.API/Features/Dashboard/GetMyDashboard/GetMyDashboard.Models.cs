using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Dashboard.GetMyDashboard
{
    public record GetMyDashboardQuery : IRequest<Response<DashboardResponse>>;

    // Everything is about the tasks assigned to the current user.
    public class DashboardResponse
    {
        public DashboardTotalsResponse Totals { get; set; }

        // Tasks per step name, in workflow order. Steps are named by users, so equal names are summed across boards.
        public List<DashboardSliceResponse> ByStep { get; set; }

        // Last 7 days (UTC), oldest first, every day present.
        public List<DashboardDayResponse> CompletedPerDay { get; set; }

        // Open (not done) tasks per board.
        public List<DashboardSliceResponse> ByBoard { get; set; }

        public List<DashboardTaskResponse> Recent { get; set; }
    }

    public class DashboardTotalsResponse
    {
        public int Total { get; set; }
        public int InProgress { get; set; }
        public int Done { get; set; }

        // Boards the user can access (admins: all).
        public int Boards { get; set; }
    }

    public class DashboardSliceResponse
    {
        public string Label { get; set; }
        public int Value { get; set; }
    }

    public class DashboardDayResponse
    {
        public DateOnly Date { get; set; }
        public int Value { get; set; }
    }

    public class DashboardTaskResponse
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public long BoardId { get; set; }
        public string BoardName { get; set; }
        public string StepName { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
