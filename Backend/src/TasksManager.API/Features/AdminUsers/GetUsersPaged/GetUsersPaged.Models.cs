using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.AdminUsers.GetUsersPaged
{
    public enum AdminUserSortEnum
    {
        NameAsc = 1,
        NameDesc = 2,
        EmailAsc = 3,
        EmailDesc = 4,
    }

    public class GetUsersPagedQuery : IRequest<Response<PagedResponse<AdminUserListResponse>>>
    {
        // Constructor with optional parameters so [AsParameters] treats every query-string value as optional.
        public GetUsersPagedQuery(
            int page = 1,
            int pageSize = 10,
            string search = null,
            bool? active = null,
            UserProfileEnum? profile = null,
            AdminUserSortEnum sort = AdminUserSortEnum.NameAsc)
        {
            Page = page;
            PageSize = pageSize;
            Search = search;
            Active = active;
            Profile = profile;
            Sort = sort;
        }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Search { get; set; }
        public bool? Active { get; set; }
        public UserProfileEnum? Profile { get; set; }
        public AdminUserSortEnum Sort { get; set; } = AdminUserSortEnum.NameAsc;
    }

    public class AdminUserListResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public bool Active { get; set; }
        public UserProfileEnum Profile { get; set; }
        public int BoardCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }
    }
}
