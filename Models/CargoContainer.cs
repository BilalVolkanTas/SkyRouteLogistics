using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkyRouteLogistics.Models
{
    public class CargoContainer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Konteyner kodu zorunludur.")]
        [Display(Name = "Konteyner Kodu")]
        public string ContainerCode { get; set; }

        [Required(ErrorMessage = "Ağırlık zorunludur.")]
        [Range(1, 100000, ErrorMessage = "Ağırlık 1 ile 100.000 kg arasında olmalıdır.")]
        [Display(Name = "Ağırlık (kg)")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "İçerik açıklaması zorunludur.")]
        [Display(Name = "İçerik")]
        public string ContentDescription { get; set; }

        [Display(Name = "Uçuş")]
        public int FlightId { get; set; }

        [ForeignKey("FlightId")]
        [Display(Name = "Uçuş")]
        public Flight Flight { get; set; }
    }
}
