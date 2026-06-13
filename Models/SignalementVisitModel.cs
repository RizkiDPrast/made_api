using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using made_api.Data;

namespace made_api.Models
{
    public class SignalementClinicFeeModel
    {
        public int SignalementId { get; set; }
        public decimal ClinicFee { get; set; }
        public string Notes { get; set; }

    }
    public class SignalementVisitModel
    {
        public int Id { get; set; }
        public int PatientId { get; set; }

        public DateTime? VisitDate { get; set; }
        public DateTime TreatmentDate { get; set; }

        [Range(0, 100)]
        public double? Temp { get; set; }
        [Range(0, 1000)]
        public double? Weight { get; set; }

        [Range(0, 1000)]
        public short? Resp { get; set; }
        [Range(0, 1000)]
        public short? Pulse { get; set; }

        public decimal ClinicFee { get; set; }
        public string Notes { get; set; }

        public string GeneralCondition { get; set; }
        public bool? Anorexia { get; set; }
        public bool? Dehydration { get; set; }
        public bool? Vomit { get; set; }
        public bool? Diarhea { get; set; }

        public bool? Infused { get; set; }
        public bool? ImmuneBoostered { get; set; }

        public string VuStatus { get; set; }
        public string SkinStatus { get; set; }
        public string AdditionalTreatmentRecommendation { get; set; }

        public SignalementVisitModel()
        {
            Vets = new HashSet<Vet>();
        }


        public virtual ICollection<Vet> Vets { get; set; }
    }

    public class SignalementDataModel
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string Anamnesis { get; set; }
        public string ClinicalSign { get; set; }
        public string Treatment { get; set; }

        public string Diagnose { get; set; }
        public string DiffDiagnose { get; set; }

        public decimal ClinicFee { get; set; }
        public string Notes { get; set; }

        public virtual Patient Patient { get; set; }
        public virtual ICollection<AppFile> AppFiles { get; set; }
        public virtual ICollection<Vet> Vets { get; set; }
        public virtual ICollection<Assistant> Assistants { get; set; }
        public virtual ICollection<Groomer> Groomers { get; set; }
      public SignalementDataModel()
        {
            AppFiles = new HashSet<AppFile>();
            Vets = new HashSet<Vet>();
            Assistants = new HashSet<Assistant>();
            Groomers = new HashSet<Groomer>();
        }
    }
}