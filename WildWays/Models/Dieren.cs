using System;
using System.ComponentModel.DataAnnotations;

namespace WildWays.Models

{
    public class Dieren
    {
        public int Id { get; set; }
        [Required]
        public string Naam { get; set; } = string.Empty;
        [Required]
        public string Grootte { get; set; } = string.Empty;
        [Required]
        public string Dieet { get; set; } = string.Empty;
        [Required]
        public string Geslacht { get; set; } = string.Empty;
        [DataType(DataType.Date)]
        public DateTime GeboorteDatum { get; set; }
        [Required]
        public string Locatie { get; set; } = string.Empty;
    }
}