using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace RealtimeTodo.Hubs
{
    public class TodoHub : Hub
    {
        public async Task SendTasks(string tasks)
        {
            await Clients.Others.SendAsync("ReceiveTasks", tasks);
        }
    }
}
