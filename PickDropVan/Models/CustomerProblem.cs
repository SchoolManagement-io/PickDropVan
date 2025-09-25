using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PickDropVan.Models
{
    public class CustomerProblem
    {
        [Key]
        public int ProblemId { get; set; }
        
        public int CustomerId { get; set; }
        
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
        [StringLength(100)]
        public string VehicleMakeModel { get; set; }
        
        [Required]
        [StringLength(20)]
        public string VehiclePlateNumber { get; set; }
        
        [Required]
        public string ProblemDescription { get; set; }
        
        [Required]
        public double LocationLatitude { get; set; }
        
        [Required]
        public double LocationLongitude { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";
        
        public int? AssignedMechanicId { get; set; }
        
        [StringLength(100)]
        public string AssignedMechanicName { get; set; }
        
        public DateTime? AssignedTime { get; set; }
        
        public DateTime? CompletedTime { get; set; }
        
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
        
        public virtual ICollection<Notification> Notifications { get; set; }
    }
} 