using TasksManager.Shared.Common;

namespace TasksManager.API.Extensions
{
    public static class ResponseExtensions
    {
        public static IResult ToApiResult<T>(this Response<T> response) => Results.Json(response, statusCode: response.Code);
    }
}
