using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using made_api.Classes;
using System.ComponentModel.DataAnnotations.Schema;

namespace made_api.Data
{
    public class Vet : UserTracker
    {
        public int Id { get; set; }
        public int SignalementId { get; set; }
        [Required]
        public string ActionName { get; set; } = C.SignalementActions_Outpatient; 
        [Required]
        public string UserId { get; set; }

        [JsonIgnore]
        public virtual ApplicationUser User { get; set; }

        [JsonIgnore]
        [InverseProperty("Vets")]
        public virtual Signalement Signalement { get; set; }

        public Vet()
        {

        }

        public Vet(Vet model)
        {
            Id = model.Id;
            SignalementId = model.SignalementId;
            UserId = model.UserId;
            ActionName = model.ActionName ?? C.SignalementActions_Outpatient;
            CreatedAt = model.CreatedAt;
            CreatedByName = model.CreatedByName;
        }

    }
}