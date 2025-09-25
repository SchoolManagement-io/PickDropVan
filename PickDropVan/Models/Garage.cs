using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace PickDropVan.Models
{
    public class Garage
    {
        [Key]
        public int GarageId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [Required]
        [StringLength(100)]
        public string GarageName { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Profile { get; set; } // Towing Only, Repair Only, Both Towing And Repair
        
        public bool OffersTowing { get; set; }
        
        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Password { get; set; }
        
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Address { get; set; }
        
        public double? Latitude { get; set; }
        
        public double? Longitude { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        [StringLength(500)]
        public string Description { get; set; }
        
        public double? Rating { get; set; }
        
        public int? RatingCount { get; set; }
        
        [StringLength(200)]
        public string OpeningHours { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual ICollection<Mechanic> Mechanics { get; set; }
    }
} 