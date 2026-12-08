using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EmlakPortali.Hubs
{
    [Authorize]
    public class EmlakHub : Hub
    {
        private static readonly ConcurrentDictionary<string, int> _onlineAdmins = new ConcurrentDictionary<string, int>();

        public override async Task OnConnectedAsync()
        {
            if (Context.User.IsInRole("Admin"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
                _onlineAdmins.AddOrUpdate(Context.User.Identity.Name, 1, (key, count) => count + 1);
                await Clients.Group("Admins").SendAsync("OnlineAdminCount", _onlineAdmins.Count);
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            if (Context.User.IsInRole("Admin"))
            {
                var userName = Context.User.Identity.Name;
                if (_onlineAdmins.AddOrUpdate(userName, 0, (key, count) => count - 1) <= 0)
                {
                    _onlineAdmins.TryRemove(userName, out _);
                }
                await Clients.Group("Admins").SendAsync("OnlineAdminCount", _onlineAdmins.Count);
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
