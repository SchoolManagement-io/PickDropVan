using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PickDropVan.Models
{
    public class ActiveService
    {
        [Key]
        public int Id { get; set; }
        
        public int ServiceRequestId { get; set; }
        
        public int GarageId { get; set; }
        
        public int CustomerId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string VehicleInfo { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string ProblemDescription { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "In Progress"; // In Progress, Completed, Cancelled
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime? CompletedAt { get; set; }
        
        // Navigation properties
        [ForeignKey("ServiceRequestId")]
        public virtual ServiceRequest ServiceRequest { get; set; }
        
        [ForeignKey("GarageId")]
        public virtual Garage Garage { get; set; }
        
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
    }
} 