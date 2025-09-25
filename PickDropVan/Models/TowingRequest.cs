using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PickDropVan.Models
{
    public class TowingRequest
    {
        [Key]
        public int TowingRequestId { get; set; }
        
        public int CustomerId { get; set; }
        
        public int? GarageId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; }
        
        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string CustomerEmail { get; set; }
        
        [StringLength(20)]
        public string CustomerPhone { get; set; }
        
        [Required]
        [StringLength(200)]
        public string VehicleInfo { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string ProblemDescription { get; set; }
        
        [Required]
        public double LocationLatitude { get; set; }
        
        [Required]
        public double LocationLongitude { get; set; }
        
        public bool IsEmergency { get; set; } = false;
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Assigned, InProgress, Completed, Cancelled
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Assignment properties
        public int? AssignedGarageId { get; set; }
        
        [StringLength(100)]
        public string AssignedGarageName { get; set; }
        
        public DateTime? AssignedTime { get; set; }
        
        // Navigation properties
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
        
        [ForeignKey("GarageId")]
        public virtual Garage Garage { get; set; }
    }
} 