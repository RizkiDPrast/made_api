using System;

namespace made_api.Models
{
    public class EventViewModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string backgroundColor { get; set; }
        public string borderColor { get; set; }
        public bool IsConfirmed { get; set; }
        public DateTime start { get; set; }
        public DateTime? end { get; set; }
    }
}