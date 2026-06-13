using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using made_api.Classes;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace made_api.Data
{
    public class Patient : UserTracker
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int AnimalTypeId { get; set; }
        [Required, StringLength(25)]
        public string Name { get; set; }
        public Sex? Sex { get; set; }
        public DateTime? DoB { get; set; }
        public string Notes { get; set; }

        [NotMapped]
        public bool VisitingToday { get; set; }
        [NotMapped]
        public bool InPatientsOnly { get; set; }

        public AppFile Avatar
        {
            get
            {
                var avatar = Avatars.FirstOrDefault();
                if (avatar == null) return null;
                return new AppFile(avatar);
            }
        }

        [NotMapped]
        public IFormFile File { get; set; }

        [NotMapped]
        public string ClientName { get; set; }

        public virtual AnimalType AnimalType { get; set; }

        //[JsonIgnore]
        public virtual Client Client { get; set; }

        public virtual ICollection<Signalement> Signalements { get; set; }

        [JsonIgnore]
        public virtual ICollection<AppFile> Avatars { get; set; }

        public Patient()
        {
            Signalements = new HashSet<Signalement>();
            Avatars = new HashSet<AppFile>();
        }
        public Patient(Patient model) : this()
        {
            if (model == null)
            {
                return;
            }

            Id = model.Id;
            ClientId = model.ClientId;
            AnimalTypeId = model.AnimalTypeId;
            Name = model.Name;
            Sex = model.Sex;
            DoB = model.DoB;

            Avatars = model.Avatars;

            if (model.Client != null)
            {
                ClientName = $"{model.Client.Code} {model.Client.Name}";
                Client = new Client(model.Client);
            }
        }

        public static Patient ForSimpleViewModel(Patient model){
            return new Patient()
            {
                Id = model.Id,
                ClientId = model.ClientId,
                AnimalTypeId = model.AnimalTypeId,
                Name = model.Name,
                Sex = model.Sex,
                DoB = model.DoB,

            };
        }

        public void Update(Patient model)
        {
            ClientId = model.ClientId;
            AnimalTypeId = model.AnimalTypeId;
            Name = model.Name;
            Sex = model.Sex;
            DoB = model.DoB;
            Notes = model.Notes;
        }

        public string Age
        {
            get
            {
                var now = DateTime.Now;
                if (!DoB.HasValue || DoB.Value > now)
                {
                    return "";
                }
                var start = DoB.Value;
                var years = now.Year - start.Year;
                var months = now.Month - start.Month;
                if (months < 0)
                {
                    years--;
                    months = 12 + months;
                }
                var days = now.Day - start.Day;
                if (days < 0)
                {
                    months--;
                }
                return years == 0 ? $"{months} bulan" : $"{years} tahun {months} bulan";
            }
        }
    }
}