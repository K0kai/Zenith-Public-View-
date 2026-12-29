using Microsoft.AspNetCore.SignalR;

namespace ArcherSolutionsServer.Connection.SignalR
{
    public class SessionTokenUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            return connection.GetHttpContext()?.Request.Query["sessionToken"].FirstOrDefault();
        }
    }
}
