using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using made_api.Models;
using Microsoft.AspNetCore.Identity;

namespace made_api.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string DisplayName { get; set; }
        public bool BlockUser { get; set; }
        public bool Online { get; set; }
        public DateTime LastActivityAt { get; set; } = DateTime.Now;

        public string RoleName { get; set; }
        public AppFile Avatar
        {
            get
            {
                var avatar = Avatars.FirstOrDefault();
                if (avatar == null) return null;
                return new AppFile(avatar);
            }
        }
        [JsonIgnore]
        public virtual ICollection<AppFile> Avatars { get; set; }
        [JsonIgnore]
        public virtual ICollection<AppFile> AppFileCreators { get; set; }
        [JsonIgnore]
        public virtual ICollection<AppFile> AppFileModifiers { get; set; }

        public ApplicationUser()
        {
            Avatars = new HashSet<AppFile>();
            AppFileCreators = new HashSet<AppFile>();
            AppFileModifiers = new HashSet<AppFile>();
        }

        public ApplicationUser(AppUserCreateViewModel model) : this()
        {
            UserName = model.UserName;
            DisplayName = model.DisplayName;
            RoleName = model.RoleName;
            Email = model.Email;
        }

        public ApplicationUser(AppUserEditViewModel model) : this()
        {
            UserName = model.UserName;
            DisplayName = model.DisplayName;
            RoleName = model.RoleName;
            Email = model.Email;
            BlockUser = model.BlockUser;
        }
    }
}