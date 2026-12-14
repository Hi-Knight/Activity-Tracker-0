using System.ComponentModel.DataAnnotations;

namespace ActivityTracker.Models
{
    public class DbSets
    {
        public int Id {get; set;} = 0;
        [Required]
        public string Name {get; set;} = "";
        public string Date {get; set;} = "";
    }
}