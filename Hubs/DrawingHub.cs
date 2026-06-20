using Microsoft.AspNetCore.SignalR;
using MyApp.Models;


namespace MyApp.Hubs
{
    public class DrawingHub : Hub
    {
        public async Task SendPoint(int x, int y, string color, int size)
        {
            await Clients.Others.SendAsync("ReceivePoint", new DrawPoint
            {
                X = x,
                Y = y,
                Color = color,
                Size = size
            });
        }

        public async Task ClearCanvas()
        {
            await Clients.All.SendAsync("ReceiveClear");
        }
    }
}


