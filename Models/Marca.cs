using System.ComponentModel.DataAnnotations;

namespace ConfiguratorAuto.Models
{
    public class Marca
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Numele mărcii este obligatoriu")]
        [Display(Name = "Marcă")]
        public string Nume { get; set; }

        public ICollection<Masina>? Masini { get; set; }
    }
}