using System.ComponentModel.DataAnnotations;

namespace ConfiguratorAuto.Models
{
    public class Client
    {
        public int ID { get; set; }

        [Required]
        public string Nume { get; set; }
        [Required]
        public string Prenume { get; set; }

        [Display(Name = "Nume Complet")]
        public string FullName
        {
            get { return Nume + " " + Prenume; }
        }

        public ICollection<Masina>? Masini { get; set; }
    }
}