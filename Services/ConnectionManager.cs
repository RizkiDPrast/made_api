
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using made_api.Data;

namespace made_api.Services
{
    public interface IConnectionManager
    {
        HubRoom HubRoom { get; set; }
        List<HubUser> HubUsers { get; }

        void Connect(ApplicationDbContext db, string roomId, string userId, string connectionId);
        List<string> ConnectionIdsByRoom(string room);
        void Disconnect(string connectionId, string userId = null);
        Task UpdateAllUserStatus(ApplicationDbContext db, string TriggeredByName);

        List<string> SwitchRoom(string userId, string toRoom, string connectionId);
    }

    public class ConnectionManager : IConnectionManager
    {
        private object locker = new Object();
        public HubRoom HubRoom { get; set; }

        public ConnectionManager()
        {
            HubRoom = new HubRoom();
        }
        // used in middleware on each request
        public async Task UpdateAllUserStatus(ApplicationDbContext db, string TriggeredByName)
        {
            using (var trx = db.Database.BeginTransaction())
            {
                try
                {
                    if (String.IsNullOrWhiteSpace(TriggeredByName)) return;

                    var affected = await db.Database.ExecuteSqlInterpolatedAsync($"update AspNetUsers set LastActivityAt = {DateTime.Now}, Online = 1 where UserName = {TriggeredByName}");
                    if (affected == 0)
                    {
                        throw new Exception($"{TriggeredByName} was not found in users table");
                    }

                    //TODO check TIMESTAMPDIFF on other db provicder
                    // set all online user's statuses to online = 0 / away when does not activity within 30 minutes
                    affected = await db.Database.ExecuteSqlRawAsync("update AspNetUsers set Online=0 where Online = 1 and TIMESTAMPDIFF(MINUTE, LastActivityAt ,utc_date()) > 30");

                    foreach (var room in HubRoom)
                    {
                        foreach (var user in room.Value)
                        {
                            if (user.UserName == TriggeredByName)
                            {
                                user.LastActivityAt = DateTime.Now;
                                break;
                            }
                        }
                    }

                    var awayUserNames = new List<string>();
                    foreach (var user in HubUsers)
                    {
                        if (user.Away)
                        {
                            awayUserNames.Add($"\"{user.UserName}\"".Replace("'", "").Replace("\\", "|"));
                        }
                    }
                    if (awayUserNames.Count() > 0)
                    {
                        // TODO: prevent Sqlinjections
                        var names = String.Join(",", awayUserNames);
                        await db.Database.ExecuteSqlInterpolatedAsync($"update AspNetUsers set Online = 0 where UserName in({names})");
                    }
                    await trx.CommitAsync();
                }
                catch (System.Exception)
                {
                    await trx.RollbackAsync();

                }
            }
        }

        public void Connect(ApplicationDbContext db, string roomId, string userId, string connectionId)
        {
            if (String.IsNullOrWhiteSpace(roomId)) return;
            if (String.IsNullOrWhiteSpace(userId)) return;
            if (String.IsNullOrWhiteSpace(connectionId)) return;

            HubUser user = null;
            if (HubRoom.ContainsKey(roomId))
            {
                var hubUsers = HubRoom.GetValueOrDefault(roomId);
                user = hubUsers.Find(x => x.Id == userId);
                if (user != null)
                {
                    user.ConnectionIds.Add(connectionId);
                    return;
                }
            }
            else
            {
                HubRoom.Add(roomId, new List<HubUser>());
            }

            var room = HubRoom.GetValueOrDefault(roomId);

            var udb = db.Users.FirstOrDefault(x => x.Id == userId);
            if (udb == null) throw new Exception($"${userId} was not found");
            user = new HubUser()
            {
                Id = udb.Id,
                UserName = udb.UserName,
                DisplayName = udb.DisplayName,
                LastActivityAt = DateTime.Now
            };
            user.ConnectionIds.Add(connectionId);

            room.Add(user);
        }

        public void Disconnect(string connectionId, string userId = null)
        {
            if (String.IsNullOrWhiteSpace(connectionId)) return;
            foreach (var item in HubRoom.Values)
            {
                if (String.IsNullOrWhiteSpace(userId))
                {
                    foreach (var u in item.ToList())
                    {
                        var found = false;
                        foreach (var id in u.ConnectionIds.ToList())
                        {
                            if (id == connectionId)
                            {
                                u.ConnectionIds.Remove(connectionId);
                                if (u.ConnectionIds.Count() == 0)
                                {
                                    item.Remove(u);
                                }
                                found = true;
                                break;
                            }
                        }
                        if (found)
                        {
                            break;
                        }
                    }
                }
                else
                {
                    var user = item.FirstOrDefault(x => x.Id == userId);
                    if (user == null) return;
                    user.ConnectionIds.Remove(connectionId);
                    if (user.ConnectionIds.Count() == 0)
                    {
                        item.Remove(user);
                    }
                }
            }
        }

        public List<HubUser> HubUsers
        {
            get
            {
                var hubUsers = new List<HubUser>();
                foreach (var users in HubRoom.Values)
                {
                    foreach (var user in users)
                    {
                        if (!hubUsers.Exists(x => x.Id == user.Id))
                        {
                            hubUsers.Add(user);
                        }
                    }
                }
                return hubUsers;
            }
        }

        public List<string> ConnectionIdsByRoom(string room)
        {
            var data = new List<string>();
            if (String.IsNullOrWhiteSpace(room)) return data;
            if (!HubRoom.ContainsKey(room)) return data;
            var users = HubRoom.GetValueOrDefault(room);

            foreach (var item in users)
            {
                data.AddRange(item.ConnectionIds);
            }
            return data;
        }

        public List<string> SwitchRoom(string userId, string toRoom, string connectionId)
        {
            var data = new List<string>();
            foreach (var room in HubRoom.Keys)
            {
                if (room.Equals(toRoom))
                {
                    continue;
                }
                var i = 0;
                foreach (var user in HubRoom[room].ToList())
                {
                    if (user.Id == userId)
                    {
                        var huser = HubRoom[toRoom].FirstOrDefault(x => x.Id == userId);
                        foreach (var id in user.ConnectionIds)
                        {
                            huser.ConnectionIds.Add(id);
                        }
                        HubRoom[room].RemoveAt(i);
                        data.AddRange(user.ConnectionIds);
                    }
                    i++;
                }
            }
            return data;
        }

    }
    // roomid with user list
    public class HubRoom : Dictionary<string, List<HubUser>>
    {

    }

    // username with connectionIds
    public class HubUser
    {
        private int minuteForAway = 30;
        public string Id { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public DateTime LastActivityAt { get; set; }

        public bool Away
        {
            get
            {
                var now = DateTime.Now;
                if (now < LastActivityAt) return false;

                var ts = now - LastActivityAt;
                return ts.Minutes > minuteForAway;
            }
        }

        public HashSet<string> ConnectionIds { get; set; }

        public HubUser()
        {
            ConnectionIds = new HashSet<string>();
        }
    }

}