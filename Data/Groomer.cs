using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using made_api.Classes;
using System.ComponentModel.DataAnnotations.Schema;

namespace made_api.Data
{
    public class Groomer : UserTracker
    {
        public int Id { get; set; }
        public int SignalementId { get; set; }
        [Required]
        public string UserId { get; set; }

        [JsonIgnore]
        public virtual ApplicationUser User { get; set; }

        [JsonIgnore]
        [InverseProperty("Groomers")]
        public virtual Signalement Signalement { get; set; }

        public Groomer()
        {

        }

        public Groomer(Groomer model)
        {
            Id = model.Id;
            SignalementId = model.SignalementId;
            UserId = model.UserId;
            CreatedAt = model.CreatedAt;
            CreatedByName = model.CreatedByName;
        }

    }
}