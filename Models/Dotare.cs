using System.ComponentModel.DataAnnotations;

namespace ConfiguratorAuto.Models
{
    public class Dotare
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Dotare")]
        public string Nume { get; set; }

        public ICollection<MasinaDotare>? MasinaDotari { get; set; }
    }
}