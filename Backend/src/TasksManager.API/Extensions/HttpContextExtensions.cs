namespace TasksManager.API.Extensions
{
    public static class HttpContextExtensions
    {
        public static string GetClientIp(this HttpContext ctx)
        {
            var forwarded = ctx.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwarded))
                return forwarded.Split(',')[0].Trim();

            return ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
    }
}
