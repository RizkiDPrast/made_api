using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using made_api.Classes;
using System.Linq;
using System.Text.Json.Serialization;
using made_api.Models;

namespace made_api.Data
{

    public class Signalement : UserTracker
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

        public string Anamnesis { get; set; }
        public string ClinicalSign { get; set; }
        public string Treatment { get; set; }

        public string Diagnose { get; set; }
        public string DiffDiagnose { get; set; }
        public string Notes { get; set; }
        //public decimal ClinicFee { get; set; }

        public int? FormPasienId { get; set; }
        public int? OnSiteId { get; set; }

        // start untuk kepentingan notification / wa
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

        // end untuk kepentingan notification / wa


        public virtual Patient Patient { get; set; }
        public virtual ICollection<AppFile> AppFiles { get; set; }
        public virtual ICollection<Vet> Vets { get; set; }
        public virtual ICollection<Assistant> Assistants { get; set; }
        public virtual ICollection<Groomer> Groomers { get; set; }

        public Signalement()
        {
            AppFiles = new HashSet<AppFile>();
            Assistants = new HashSet<Assistant>();
            Vets = new HashSet<Vet>();
            Groomers = new HashSet<Groomer>();
        }

        public Signalement(Signalement model) : this()
        {
            if (model == null)
            {
                return;
            }
            Id = model.Id;
            PatientId = model.PatientId;
            TreatmentDate = model.TreatmentDate;
            VisitDate = model.VisitDate;
            Temp = model.Temp;
            Weight = model.Weight;
            Resp = model.Resp;
            Pulse = model.Pulse;
            Anamnesis = model.Anamnesis;
            ClinicalSign = model.ClinicalSign;
            Treatment = model.Treatment;

            Diagnose = model.Diagnose;
            DiffDiagnose = model.DiffDiagnose;

            //ClinicFee = model.ClinicFee;
            Notes = model.Notes;

            GeneralCondition = model.GeneralCondition;
            Anorexia = model.Anorexia;
            Dehydration = model.Dehydration;
            Vomit = model.Vomit;
            Diarhea = model.Diarhea;

            Infused = model.Infused;
            ImmuneBoostered = model.ImmuneBoostered;

            VuStatus = model.VuStatus;
            SkinStatus = model.SkinStatus;
            AdditionalTreatmentRecommendation = model.AdditionalTreatmentRecommendation;

            Patient = new Patient(model.Patient);

            if (model.Vets != null)
            {
                var vets = new List<Vet>();
                foreach (var item in model.Vets)
                {
                    vets.Add(new Vet(item));
                }
                Vets = vets;
            }


            if (model.Groomers != null)
            {
                var groomers = new List<Groomer>();
                foreach (var item in model.Groomers)
                {
                    groomers.Add(new Groomer(item));
                }
                Groomers = groomers;
            }

            if (model.Assistants != null)
            {
                var assistants = new List<Assistant>();
                foreach (var item in model.Assistants)
                {
                    assistants.Add(new Assistant(item));
                }
                Assistants = assistants;
            }
        }

        //public void Update(SignalementClinicFeeModel model)
        //{
        //    ClinicFee = model.ClinicFee;
        //    Notes = model.Notes;
        //}

        public void Update(SignalementVisitModel model, ApplicationDbContext db)
        {
            PatientId = model.PatientId;
            VisitDate = model.VisitDate.HasValue ? model.VisitDate.Value : null;
            TreatmentDate = model.TreatmentDate;
            Temp = model.Temp;
            Weight = model.Weight;
            Resp = model.Resp;
            Pulse = model.Pulse;

            //ClinicFee = model.ClinicFee;
            Notes = model.Notes;

            GeneralCondition = model.GeneralCondition;
            Anorexia = model.Anorexia;
            Dehydration = model.Dehydration;
            Vomit = model.Vomit;
            Diarhea = model.Diarhea;

            Infused = model.Infused;
            ImmuneBoostered = model.ImmuneBoostered;

            VuStatus = model.VuStatus;
            SkinStatus = model.SkinStatus;
            AdditionalTreatmentRecommendation = model.AdditionalTreatmentRecommendation;

            foreach (var item in Vets.ToList())
            {
                var existed = model.Vets?.FirstOrDefault(x =>
                x.UserId == item.UserId
                );

                if (existed != null)
                {
                    model.Vets.Remove(existed);
                }
                else
                {
                    Vets.Remove(item);
                }
            }

            foreach (var item in model.Vets.ToList())
            {
                item.SignalementId = Id;
                db.Vet.Add(item);
            }

            db.SaveChanges();
        }

        public void Update(SignalementDataModel model, ApplicationDbContext db)
        {
            PatientId = model.PatientId;
            Anamnesis = model.Anamnesis;
            ClinicalSign = model.ClinicalSign;
            Treatment = model.Treatment;

            Diagnose = model.Diagnose;
            DiffDiagnose = model.DiffDiagnose;

            //ClinicFee = model.ClinicFee;
            Notes = model.Notes;

            foreach (var item in Vets.ToList())
            {
                var existed = model.Vets?.FirstOrDefault(x =>
                x.UserId == item.UserId
                && x.ActionName == item.ActionName
                );

                if (existed != null)
                {
                    model.Vets.Remove(existed);
                }
                else
                {
                    Vets.Remove(item);
                }
            }

            if (model.Vets != null)
            {
                foreach (var item in model.Vets.ToList())
                {
                    item.SignalementId = Id;
                    db.Vet.Add(item);
                }
            }

            foreach (var item in Assistants.ToList())
            {
                var existed = model.Assistants?.FirstOrDefault(x =>
                x.UserId == item.UserId
                );

                if (existed != null)
                {
                    model.Assistants.Remove(existed);
                }
                else
                {
                    Assistants.Remove(item);
                }
            }

            if (model.Assistants != null)
            {
                foreach (var item in model.Assistants.ToList())
                {
                    item.SignalementId = Id;
                    db.Assistant.Add(item);
                }
            }

            foreach (var item in Groomers.ToList())
            {
                var existed = model.Groomers?.FirstOrDefault(x =>
                x.UserId == item.UserId
                );

                if (existed != null)
                {
                    model.Groomers.Remove(existed);
                }
                else
                {
                    Groomers.Remove(item);
                }
            }

            if (model.Groomers != null)
            {
                foreach (var item in model.Groomers.ToList())
                {
                    item.SignalementId = Id;
                    db.Groomer.Add(item);
                }
            }

            db.SaveChanges();
        }

        public void Update(Signalement model, ApplicationDbContext db)
        {
            PatientId = model.PatientId;
            VisitDate = model.VisitDate;
            Temp = model.Temp;
            Weight = model.Weight;
            Resp = model.Resp;
            Pulse = model.Pulse;
            Anamnesis = model.Anamnesis;
            ClinicalSign = model.ClinicalSign;
            Treatment = model.Treatment;

            Diagnose = model.Diagnose;
            DiffDiagnose = model.DiffDiagnose;
            Notes = model.Notes;

            foreach (var item in Vets.ToList())
            {
                var existed = model.Vets.FirstOrDefault(x =>
                x.UserId == item.UserId
                && x.ActionName == item.ActionName
                );

                if (existed != null)
                {
                    model.Vets.Remove(existed);
                }
                else
                {
                    Vets.Remove(item);
                }
            }

            foreach (var item in model.Vets.ToList())
            {
                db.Vet.Add(item);
            }

            foreach (var item in Assistants.ToList())
            {
                var existed = model.Assistants.FirstOrDefault(x =>
                x.UserId == item.UserId
                );

                if (existed != null)
                {
                    model.Assistants.Remove(existed);
                }
                else
                {
                    Assistants.Remove(item);
                }
            }

            foreach (var item in model.Assistants.ToList())
            {
                db.Assistant.Add(item);
            }

            foreach (var item in Groomers.ToList())
            {
                var existed = model.Groomers.FirstOrDefault(x =>
                x.UserId == item.UserId
                );

                if (existed != null)
                {
                    model.Groomers.Remove(existed);
                }
                else
                {
                    Groomers.Remove(item);
                }
            }

            foreach (var item in model.Groomers.ToList())
            {
                db.Groomer.Add(item);
            }

            db.SaveChanges();
        }
    }

}