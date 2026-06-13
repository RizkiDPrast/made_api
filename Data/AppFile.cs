using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using made_api.Classes;
using made_api;

namespace made_api.Data
{
    public class AppFile : UserTracker
    {
        public int Id { get; set; }
        public int? SignalementId { get; set; }

        [StringLength(256)]
        public string AvatarUserId { get; set; }

        public int? AvatarClientId { get; set; }
        public int? PatientId { get; set; }

        [JsonIgnore]
        public string RootPath { get; set; }
        [JsonIgnore]
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public string FileUri { get; set; } // use full url

        public string Description { get; set; }



        public async Task Store(IFormFile file, string description, string folder = "general", string filename = null)
        {
            var dir = Path.Combine("UploadedContent", folder.SafePath(), DateTime.Now.ToString("yyyyMMdd"));
            var path = Path.Combine(Environment.CurrentDirectory, dir);
            var name = Guid.NewGuid().ToString();
            if (!String.IsNullOrWhiteSpace(filename))
            {
                name = filename.SafePath();
            }

            name = name + file.FileName.Substring(file.FileName.LastIndexOf("."));

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            var fullPath = Path.Combine(path, name);
            if (File.Exists(fullPath))
            {
                throw new Exception("File with the same name is already exists. Please try again");
            }

            using (var fr = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fr);
            }

            FilePath = fullPath;
            FileName = file.FileName;
            FileType = file.ContentType;
            FileSize = file.Length;
            FileUri = $"{Startup.Host}/{dir}/{name}";
            Description = description;
        }

        //deleting file if any
        public void RemoveFile()
        {

            if (FilePath != null && File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
        }

        public AppFile()
        {

        }
        public AppFile(AppFile model)
        {
            Id = model.Id;
            SignalementId = model.SignalementId;
            AvatarUserId = model.AvatarUserId;
            RootPath = model.RootPath;
            FilePath = model.FilePath;
            FileName = model.FileName;
            FileType = model.FileType;
            FileSize = model.FileSize;
            FileUri = model.FileUri;
            Description = model.Description;
        }

        [JsonIgnore]
        public virtual Signalement Signalement { get; set; }
        [ForeignKey("AvatarUserId")]
        [InverseProperty("Avatars")]
        [JsonIgnore]

        public virtual ApplicationUser AvatarUser { get; set; }
        public virtual Client AvatarClient { get; set; }
        public virtual Patient Patient { get; set; }
    }
}