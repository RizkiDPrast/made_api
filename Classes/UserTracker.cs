using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using made_api.Data;

namespace made_api.Classes
{
    public interface IUserTracker
    {
        DateTime CreatedAt { get; set; }
        string CreatedBy { get; set; }

        string CreatedByName { get; set; }
        DateTime ModifiedAt { get; set; }
        string ModifiedBy { get; set; }
        string ModifiedByName { get; set; }
    }

    public class UserTracker : IUserTracker
    {
        public UserTracker()
        {

        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [JsonIgnore]
        public string CreatedBy { get; set; }

        public string CreatedByName { get; set; }
        public DateTime ModifiedAt { get; set; } = DateTime.Now;
        [JsonIgnore]
        public string ModifiedBy { get; set; }
        public string ModifiedByName { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual ApplicationUser CreatedByUser { get; set; }
        [ForeignKey("ModifiedBy")]
        public virtual ApplicationUser ModifiedByUser { get; set; }
    }
}