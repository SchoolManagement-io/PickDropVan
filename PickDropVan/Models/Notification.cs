using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PickDropVan.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }
        
        public int ProblemId { get; set; }
        
        public int MechanicId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active";
        
        [Required]
        public DateTime ExpiryTime { get; set; }
        
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("ProblemId")]
        public virtual CustomerProblem Problem { get; set; }
        
        [ForeignKey("MechanicId")]
        public virtual Mechanic Mechanic { get; set; }
    }
} 