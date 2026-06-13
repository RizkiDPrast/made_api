using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace made_api.Data
{
    public class Appointment
    {
        public int Id { get; set; }
        [Required]
        public int AppointmentTypeId { get; set; }
        public int? ClientId { get; set; }
        [Required, StringLength(25)]
        public string Name { get; set; }
        [StringLength(20), Phone]
        public string WaPhone { get; set; }
        public string OtherPhones { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public DateTime DueDateEnd { get; set; }
        [Required]
        public string Note { get; set; }
        public bool ConfirmedByClient { get; set; }

        public virtual AppointmentType AppointmentType { get; set; }
        public virtual Client Client { get; set; }

        public Appointment()
        {

        }
        public Appointment(Appointment model)
        {
            Id = model.Id;
            AppointmentTypeId = model.AppointmentTypeId;
            ClientId = model.ClientId;
            Name = model.Name;
            WaPhone = model.WaPhone;
            OtherPhones = model.OtherPhones;
            DueDate = model.DueDate;
            Note = model.Note;
            ConfirmedByClient = model.ConfirmedByClient;
        }
    }

    public class AppointmentType
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string ColorCode { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }

        public AppointmentType()
        {
            Appointments = new HashSet<Appointment>();
        }
    }
}