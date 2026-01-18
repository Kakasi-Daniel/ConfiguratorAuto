using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConfiguratorAuto.Models
{
    public class Masina
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Model Mașină")]
        public string Model { get; set; }

        [Range(1900, 2100, ErrorMessage = "Anul trebuie să fie valid (1900-2100)")]
        [Display(Name = "Anul Fabricării")]
        public int AnulFabricarii { get; set; }

        [Display(Name = "Marcă")]
        public int? MarcaID { get; set; }

        public Marca? Marca { get; set; }

        [Display(Name = "Client")]
        public int? ClientID { get; set; }

        public Client? Client { get; set; }

        [Display(Name = "Dotări Opționale")]
        public ICollection<MasinaDotare>? MasinaDotari { get; set; }
    }
}