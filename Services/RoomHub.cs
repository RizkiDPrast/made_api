using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Primitives;
using made_api.Data;
using Microsoft.EntityFrameworkCore;

namespace made_api.Services
{
    [Authorize]
    public class RoomHub : Hub
    {
        IConnectionManager cm;
        ApplicationDbContext db;
        public RoomHub(IConnectionManager cm, ApplicationDbContext db)
        {
            this.cm = cm;
            this.db = db;
        }

        string CurrentRoom
        {
            get
            {
                // StringValues roomId;
                // if (Context.GetHttpContext().Request.Headers.TryGetValue("X-Room", out roomId))
                // {
                //     return roomId.ToString();
                // }
                // return null;

                return Context.GetHttpContext().Request.Query["room"];
            }
        }

        public override async Task OnConnectedAsync()
        {
            var roomId = CurrentRoom;
            if (roomId != null)
            {
                cm.Connect(db, roomId.ToString(), Context.UserIdentifier, Context.ConnectionId);

                // check other user devices logged in different room
                var data = cm.SwitchRoom(Context.UserIdentifier, CurrentRoom, Context.ConnectionId);
                if (data.Count() > 0)
                {
                    await Clients.Clients(data).SendAsync("roomSwitched", CurrentRoom);
                }

                await Clients.Caller.SendAsync("hubRoomReceived", cm.HubRoom, cm.HubUsers);
            }
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            cm.Disconnect(Context.ConnectionId, Context.UserIdentifier);
            return Task.CompletedTask;
        }

        public async Task MoveClient(string toRoom, int onSiteId)
        {
            var model = db.OnSite.FirstOrDefault(x => x.Id == onSiteId);
            if (model == null) throw new Exception($"OnSite id {onSiteId} was not found");

            var cr = model.Room;
            if (String.IsNullOrWhiteSpace(toRoom) || cr.Equals(toRoom)) throw new Exception("Invalid params [toRoom]");
            model.Remark = $"{cr ?? ""} -> {toRoom}";
            model.Room = toRoom;
            await db.SaveChangesAsync();

            await Clients.All.SendAsync("clientMoved", model);
            // var users = cm.ConnectionIdsByRoom(toRoom);
            // if (users.Count() > 0)
            // {
            //     await Clients.Clients(users).SendAsync("clientMoved", model);
            // }
        }

        public async Task SwitchRoom(string toRoom)
        {
            cm.Connect(db, toRoom, Context.UserIdentifier, Context.ConnectionId);
            // check other user devices logged in different room
            var data = cm.SwitchRoom(Context.UserIdentifier, toRoom, Context.ConnectionId);
            //if (data.Count() > 0)
            //{
            //    await Clients.Clients(data).SendAsync("roomSwitched", toRoom, cm.HubRoom);
            //}
            await Clients.All.SendAsync("roomSwitched", toRoom, cm.HubRoom);
        }

        public async Task UpdateBoardingCount(int count){
            await Clients.All.SendAsync("boardingCount", count);
        }

        public async Task NewClientAdded(int clientId)
        {
            var model = db.Client.FirstOrDefault(x => x.Id == clientId);
            if(model != null) { 
                await Clients.All.SendAsync("clientAdded", model);
            }
        }

        public async Task NewPetAdded(int petId)
        {
            var model = db.Patient.Include(x => x.Client).FirstOrDefault(x => x.Id == petId);
            if (model != null)
            {
                await Clients.All.SendAsync("petAdded", model);
            }
        }

        public async Task PetBoarded(string petName, string byUser)
        {
            await Clients.All.SendAsync("petBoarded", new { petName, byUser });
        }

    }
}