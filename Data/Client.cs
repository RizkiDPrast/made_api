using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using made_api.Classes;
using Microsoft.EntityFrameworkCore;

namespace made_api.Data
{
    public class Client : UserTracker, IEqualityComparer<Client>
    {
        public int Id { get; set; }
        [Required, StringLength(25)]
        public string Code { get; set; }
        [StringLength(16)]
        public string IcNumber { get; set; } // ktp
        [Required, StringLength(25)]
        public string Name { get; set; }
        public string Address { get; set; }
        [StringLength(20), Phone]
        public string WaPhone { get; set; }
        public string OtherPhones { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string Notes { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal TotalSales { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int TotalPets { get; set; }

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
        public bool AddAsTodayVisitor { get; set; }

        [JsonIgnore]
        public virtual ICollection<AppFile> Avatars { get; set; }

        public virtual ICollection<Patient> Patients { get; set; }

        public virtual ICollection<DepositTransaction> DepositTransactions { get; set; }

        [NotMapped]
        public OnSite ActiveOnSite { get; set; }
        internal void UpdateModified()
        {
            ModifiedAt = DateTime.Now;
        }

        public bool Equals([AllowNull] Client x, [AllowNull] Client y)
        {
            if (x == null && y == null)
            {
                return true;
            }
            else if (x == null || y == null)
            {
                return false;
            }
            else if (x.Code == y.Code)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public int GetHashCode([DisallowNull] Client obj)
        {
            return $"{obj.Id}{obj.Code}{obj.IcNumber}".GetHashCode();
        }

        public Client()
        {
            Code = "-"; // only to bypass modelstate validation
            Patients = new HashSet<Patient>();
            Avatars = new HashSet<AppFile>();
        }


        public Client(Client model) : this()
        {
            this.Id = model.Id;
            this.Code = model.Code;
            this.IcNumber = model.IcNumber;
            this.Name = model.Name;
            this.Address = model.Address;
            this.WaPhone = model.WaPhone;
            this.OtherPhones = model.OtherPhones;
            this.Email = model.Email;
            this.Notes = model.Notes;

            this.TotalPets = model.TotalPets;
            this.TotalSales = model.TotalSales;

            this.CreatedAt = model.CreatedAt;
            this.CreatedBy = model.CreatedBy;
            this.ModifiedAt = model.ModifiedAt;
            this.ModifiedBy= model.ModifiedBy;

            if(model.Patients != null)
            {
                foreach (var item in model.Patients)
                {
                    var p = Patient.ForSimpleViewModel(item);

                    Patients.Add(p);
                }
            }
        }

        // use trigger
        //public static async Task UpdateTotalSalesAsync(int clientId, ApplicationDbContext db) 
        //{
        //    var tot = db.TotalSale.Where(x => x.ClientId == clientId).Sum(x => (decimal?)x.Total) ?? 0;
        //    await db.Database.ExecuteSqlInterpolatedAsync($"update client set totalsales = {tot} where id like {clientId}");
        //}

        // use trigger
        //public static async Task UpdateTotalPetsAsync(int clientId, ApplicationDbContext db)
        //{
        //    var tot = db.Patient.Where(x => x.ClientId == clientId).Count();
        //    await db.Database.ExecuteSqlInterpolatedAsync($"update client set totalpets = {tot} where id like {clientId}");
        //}
    }
}
