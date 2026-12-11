using System.Text.Json;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;
using TasksManager.Shared.Services.Logging.Models;
using Microsoft.AspNetCore.Http;

namespace TasksManager.Shared.Services.Logging
{
    public class LogService(TasksManagerDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        private static readonly JsonSerializerOptions _json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public async Task CreateAsync(CreateLogModel model, CancellationToken ct = default)
        {
            var log = new Log
            {
                Severity = (int)model.Severity,
                Type = (int)model.Type,
                SubType = (int)model.SubType,
                Message = model.Message,
                ResponsibleId = model.ResponsibleId,
                AffectedUserId = model.AffectedUserId,
                AffectedBoardId = model.AffectedBoardId,
                AffectedTaskId = model.AffectedTaskId,
                IpAddress = GetClientIp(),
                CreatedAt = DateTime.UtcNow,
            };

            if (model.DetailsData != null && !string.IsNullOrEmpty(model.DetailsDataType))
            {
                log.LogDetails.Add(new LogDetail
                {
                    Details = JsonSerializer.Serialize(model.DetailsData, _json),
                    DetailsDataType = model.DetailsDataType,
                });
            }

            db.Logs.Add(log);
            await db.SaveChangesAsync(ct);
        }

        private string GetClientIp()
        {
            var ctx = httpContextAccessor.HttpContext;
            if (ctx is null)
                return null;

            var forwarded = ctx.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwarded))
                return forwarded.Split(',')[0].Trim();

            return ctx.Connection.RemoteIpAddress?.ToString();
        }
    }
}
