using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PickDropVan.Models
{
    public class ServiceRequest
    {
        [Key]
        public int Id { get; set; }
        
        public int CustomerId { get; set; }
        
        public int? GarageId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; }
        
        [Required]
        [StringLength(200)]
        public string VehicleInfo { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string ProblemDescription { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected, Completed
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime? AcceptedAt { get; set; }
        
        // Navigation properties
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
        
        [ForeignKey("GarageId")]
        public virtual Garage Garage { get; set; }
    }
} 