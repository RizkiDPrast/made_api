using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using made_api.Classes;

namespace made_api.Data
{
    public class Supplier : UserTracker
    {
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; }
        public string Phones { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }

        public virtual ICollection<Purchase> Purchases { get; set; }

        public Supplier()
        {
            Purchases = new HashSet<Purchase>();
        }
    }
}