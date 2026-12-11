using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.AdminUsers.GetUsersPaged
{
    public class GetUsersPagedHandler(GetUsersPagedRepository repository, UserContext userContext)
        : IRequestHandler<GetUsersPagedQuery, Response<PagedResponse<AdminUserListResponse>>>
    {
        public async Task<Response<PagedResponse<AdminUserListResponse>>> Handle(GetUsersPagedQuery request, CancellationToken ct)
        {
            if (!await userContext.IsAdmin())
                return Response<PagedResponse<AdminUserListResponse>>.Error("Not allowed.", 403);

            request.Page = Math.Max(1, request.Page);
            request.PageSize = Math.Clamp(request.PageSize, 1, 100);

            var (items, total) = await repository.GetPagedAsync(request, ct);

            var userIds = items
                .SelectMany(i => new[] { i.User.CreatedBy, i.User.UpdatedBy })
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .Distinct()
                .ToList();

            var userNames = await repository.GetUserNamesAsync(userIds, ct);

            return new PagedResponse<AdminUserListResponse>
            {
                Items = items.Select(i => new AdminUserListResponse
                {
                    Id = i.User.Id,
                    Name = i.User.Name,
                    Email = i.User.Email,
                    Active = i.User.Active,
                    Profile = (UserProfileEnum)i.User.Profile,
                    BoardCount = i.BoardCount,
                    CreatedAt = i.User.CreatedAt,
                    UpdatedAt = i.User.UpdatedAt,
                    CreatedByName = i.User.CreatedBy.HasValue && userNames.TryGetValue(i.User.CreatedBy.Value, out var cn) ? cn : null,
                    UpdatedByName = i.User.UpdatedBy.HasValue && userNames.TryGetValue(i.User.UpdatedBy.Value, out var un) ? un : null,
                }).ToList(),
                Total = total,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)total / request.PageSize),
            };
        }
    }
}
