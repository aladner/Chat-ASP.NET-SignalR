using Microsoft.AspNetCore.SignalR;

namespace Chat.MVC.Hubs
{
    public class MensajeHub : Hub
    {

        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "chat-publico");
            await base.OnConnectedAsync();
        }

    }
}
