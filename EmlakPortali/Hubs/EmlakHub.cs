using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EmlakPortali.Hubs
{
    [Authorize]
    public class EmlakHub : Hub
    {
        private static int _onlineAdminCount = 0;

        public override async Task OnConnectedAsync()
        {
            if (Context.User.IsInRole("Admin"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
                Interlocked.Increment(ref _onlineAdminCount);
                await Clients.Group("Admins").SendAsync("OnlineAdminCount", _onlineAdminCount);
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            if (Context.User.IsInRole("Admin"))
            {
                Interlocked.Decrement(ref _onlineAdminCount);
                await Clients.Group("Admins").SendAsync("OnlineAdminCount", _onlineAdminCount);
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
