using System;
using System.ComponentModel.DataAnnotations;

namespace WildWays.Models

{
    public class Transports
    {
        public int Id { get; set; }
        [Required]
        public string WagonType { get; set; } = string.Empty;
       
        public int MaxPunten { get; set; }
      
        public bool Experimenteel { get; set; }  
     
        public DateTime Aangemaakt { get; set; }
        [Required]
        public string Locatie { get; set; } = string.Empty;
    }
}