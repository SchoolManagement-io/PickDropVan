using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PickDropVan.Models
{
    public class Mechanic
    {
        [Key]
        public int MechanicId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }
        
        [NotMapped]
        public string Name => $"{FirstName} {LastName}";
        
        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Password { get; set; }
        
        [StringLength(20)]
        public string Phone { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public bool IsAvailable { get; set; } = true;
        
        [StringLength(200)]
        public string Address { get; set; }
        
        public double Latitude { get; set; }
        
        public double Longitude { get; set; }
        
        public double? Rating { get; set; }
        
        public int? RatingCount { get; set; }
        
        [StringLength(500)]
        public string Specialization { get; set; }
        
        public int YearsOfExperience { get; set; }
        
        public int? GarageId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual ICollection<Notification> Notifications { get; set; }
        
        [ForeignKey("GarageId")]
        public virtual Garage Garage { get; set; }
    }
} 