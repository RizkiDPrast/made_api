using made_api.Classes;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace made_api.Data
{
    public class SignalementNotification : UserTracker
    {
        public SignalementNotification()
        {
            
        }
        public SignalementNotification(SignalementNotification item)
        {
            Id = item.Id;
            Title = item.Title;
            Content = item.Content;
            ResolvedAt = item.ResolvedAt;
            Status = item.Status;
            Signalement = new Signalement(item.Signalement);
        }

        public int Id { get; set; }
        [StringLength(80)]
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string Status { get; set; }

        [ForeignKey("Id")]
        public virtual Signalement Signalement { get; set; }
    }
}
