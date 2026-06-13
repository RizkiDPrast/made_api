using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace made_api.Models
{
    public class SalesUpdateStatusModel
    {
        public bool IsTracked { get; set; }
        [StringLength(100)]
        public string Note { get; set; }
    }
}
