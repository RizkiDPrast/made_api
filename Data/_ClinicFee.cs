//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//using System.Linq;
//using System.Text.Json.Serialization;
//using System.Threading.Tasks;
//using made_api.Classes;
//using Microsoft.EntityFrameworkCore;

//namespace made_api.Data
//{
//    public class ClinicFee : UserTracker
//    {
//        public int Id { get; set; }

//        public int ClientId { get; set; }
//        public int? SignalementId { get; set; }

//        public int? OnSiteId { get; set; }
//        public decimal Fee { get; set; }
//        public string Notes { get; set; }
//        public virtual Signalement Signalement { get; set; }
//        public virtual OnSite OnSite { get; set; }
//        public virtual Client Client { get; set; }

//    }
//}