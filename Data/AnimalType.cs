using System.ComponentModel.DataAnnotations;
using made_api.Classes;

namespace made_api.Data
{
    public class AnimalType : UserTracker
    {
        public int Id { get; set; }
        [Required, StringLength(25)]
        public string Name { get; set; }
    }
}