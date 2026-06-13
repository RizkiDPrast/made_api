using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using made_api.Classes;
using Microsoft.EntityFrameworkCore;

namespace made_api.Data
{
    public class OnsitePet : UserTracker 
    {
        public OnsitePet()
        {

        }
        public OnsitePet(OnsitePet y)
        {
            Id = y.Id;
            OnSiteId = y.OnSiteId;
            PatientId = y.PatientId;
            PetName = y.PetName;
            Patient = new Patient(y.Patient);
        }

        public int Id { get; set; }

        public int OnSiteId { get; set; }
        public int PatientId { get; set; }
        public string PetName { get; set; }

        public virtual OnSite OnSite { get; set; }
        public virtual Patient Patient { get; set; }
    }

    public class OnSite : UserTracker
    {
        public int Id { get; set; }
        public Nullable<int> ClientId { get; set; }
        public Nullable<int> PatientId { get; set; }

        public int? QueueNumber { get; set; }

        [Required, StringLength(25)]
        public string Room { get; set; }
        public string Remark { get; set; }
        public bool Deleted { get; set; }

        public int? OnSiteId { get; set; } // for boarding reference

        public virtual Client Client { get; set; }
        public virtual Patient Patient { get; set; }
        [ForeignKey("OnSiteId")]
        [JsonIgnore]
        public virtual OnSite OnSiteBoarding { get; set; }

        public virtual ICollection<Signalement> Signalements { get; set; }
        //public virtual ICollection<ClinicFee> ClinicFees { get; set; }
        public virtual ICollection<TotalSale> TotalSales { get; set; }
        public virtual ICollection<OnSite> InPatients { get; set; }

        public virtual ICollection<OnsitePet> OnsitePets { get; set; }
        public OnSite()
        {
            Signalements = new HashSet<Signalement>();
            //ClinicFees = new HashSet<ClinicFee>();
            TotalSales = new HashSet<TotalSale>();
            InPatients = new HashSet<OnSite>();
            OnsitePets = new HashSet<OnsitePet>();
        }

        public OnSite(OnSite model) : this()
        {
            Id = model.Id;
            ClientId = model.ClientId;
            PatientId = model.PatientId;
            Deleted = model.Deleted;

            CreatedAt = model.CreatedAt;
            CreatedBy = model.CreatedBy;
            ModifiedAt = model.ModifiedAt;

            Room = model.Room;
            Remark = model.Remark;

            if (model.Patient != null)
            {
                Patient = new Patient(model.Patient);
            }

            if (model.Client != null)
            {
                Client = new Client(model.Client);
            }
        }

        public DateTime StartAt { get { return CreatedAt; } }
        public DateTime EndAt { get { return ModifiedAt; } }

        [NotMapped]
        public List<Patient> Patients { get; set; }


        public static int? GetOpenOnSiteIdFromPatient(int? patientId, ApplicationDbContext db)
        {
            if (patientId == null) return null;
            var clientId = db.Patient.Where(x => x.Id == patientId).Select(x => x.ClientId).FirstOrDefault();
            if (clientId > 0)
            {
                var osId = db.OnSite.Where(x => !x.Deleted && x.ClientId == clientId).Select(x => (int?) x.Id).FirstOrDefault();
                return osId;
            }

            return null;
        }

        public static int? GetOpenOnSiteIdFromClient(int? clientId, ApplicationDbContext db)
        {
            if (clientId == null) return null;

            var dt = DateTime.Now;
            var osId = db.OnSite.Where(x => !x.Deleted && x.ClientId == clientId && x.CreatedAt.Year == dt.Year && x.CreatedAt.Month == dt.Month && x.CreatedAt.Day == dt.Day).Select(x => (int?) x.Id).FirstOrDefault();
            return osId;
        }

        public int GenerateEnqueueNumber(ApplicationDbContext db, DateTime visitDate) {
            var date = visitDate;
            var latest = db.OnSite.Where(x => x.CreatedAt.Year == date.Year && x.CreatedAt.Month == date.Month && x.CreatedAt.Day == date.Day)
                .OrderByDescending(x => x.CreatedAt).OrderByDescending(x => x.QueueNumber).Select(x => x.QueueNumber).FirstOrDefault() ?? 0;
            
            QueueNumber = ++latest;

            return latest;
        }

        public static async  Task<int?> GenerateOnsiteFromPatientIdsIfRequired(List<int> patientIds, ApplicationDbContext _db, DateTime? visitDate) 
        {
            var tomorow = DateTime.Now.Date.AddDays(1);
            if (!visitDate.HasValue || visitDate >= tomorow) return null;
            int? osId = null;

            var fpid = patientIds.FirstOrDefault();
            OnSite os = null;
            if (fpid != 0)
            {
                var client = await _db.Client.FirstOrDefaultAsync(x => x.Patients.Any(y => y.Id == fpid));
                if (client != null)
                {
                    var dt = visitDate.Value;
                    os = _db.OnSite.FirstOrDefault(x => !x.Deleted && x.ClientId == client.Id && x.CreatedAt.Year == dt.Year && x.CreatedAt.Month == dt.Month && x.CreatedAt.Day == dt.Day);
                    if (os == null)
                    {
                        var oldDate = dt.Date < DateTime.Now.Date; 
                        os = new OnSite()
                        {
                            ClientId = client.Id,
                            Room = "fd",
                            Remark = null,
                            CreatedAt = dt,
                            Deleted = oldDate
                        };
                        os.GenerateEnqueueNumber(_db, dt);
                        _db.OnSite.Add(os);
                    }

                    client.UpdateModified();
                    await _db.SaveChangesAsync();
                    osId = os.Id;
                }
            }
            return osId;
        }

        public static async Task<int?> GenerateOnsiteFromClientIdIfRequired(int clientId, ApplicationDbContext _db, DateTime? visitDate)
        {
            var tomorow = DateTime.Now.Date.AddDays(1);
            if (!visitDate.HasValue || visitDate >= tomorow) return null; 
            int? osId = null;

            OnSite os = null;
            var client = await _db.Client.FirstOrDefaultAsync(x => x.Id == clientId);
            if (client != null)
            {
                var dt = visitDate.Value;
                os = _db.OnSite.FirstOrDefault(x => !x.Deleted && x.ClientId == client.Id && x.CreatedAt.Year == dt.Year && x.CreatedAt.Month == dt.Month && x.CreatedAt.Day == dt.Day);
                if (os == null)
                {
                    var oldDate = dt.Date < DateTime.Now.Date;
                    os = new OnSite()
                    {
                        ClientId = client.Id,
                        Room = "fd",
                        Remark = null,
                        CreatedAt = dt,
                        Deleted = oldDate
                    };
                    os.GenerateEnqueueNumber(_db, dt);
                    _db.OnSite.Add(os);
                }

                client.UpdateModified();
                await _db.SaveChangesAsync();
                osId = os.Id;
            }
            return osId;
        }
    }
}