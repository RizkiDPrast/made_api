using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace made_api.Models
{
    public class SignalementFileUploadModel
    {
        [Required]
        public IFormFile File { get; set; }
        [Required]
        public string Description { get; set; }
    }
}