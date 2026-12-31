using System.ComponentModel.DataAnnotations;

namespace SkyRouteLogistics.Models
{
    public class Flight
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Uçuş numarası zorunludur.")]
        [RegularExpression(@"^(?!\d{2})[A-Z0-9]{2}-?\d{1,4}$", ErrorMessage = "Uçuş numarası TK1920 biçiminde olmalıdır.")]
        [Display(Name = "Uçuş No")]
        public string FlightNumber { get; set; }

        [Required(ErrorMessage = "Kalkış noktası zorunludur.")]
        [Display(Name = "Kalkış")]
        public string Departure { get; set; }

        [Required(ErrorMessage = "Varış noktası zorunludur.")]
        [Display(Name = "Varış")]
        public string Destination { get; set; }

        public List<CargoContainer> CargoContainers { get; set; }
    }
}
