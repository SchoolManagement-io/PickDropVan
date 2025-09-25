using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PickDropVan.Data;
using PickDropVan.Models;
using Microsoft.AspNetCore.SignalR;
using PickDropVan.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PickDropVan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ServiceTrackingHub> _hubContext;
        
        public ServiceController(ApplicationDbContext context, IHubContext<ServiceTrackingHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
        
        /// <summary>
        /// Gets service history for a customer
        /// </summary>
        [HttpGet("customer/{customerId}/history")]
        public async Task<IActionResult> GetCustomerHistory(int customerId)
        {
            // Validate customer exists
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null)
            {
                return NotFound(new { success = false, message = "Customer not found" });
            }
            
            // Get customer problems (service history)
            var serviceHistory = await _context.CustomerProblems
                .Where(p => p.CustomerId == customerId)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new {
                    p.ProblemId,
                    p.VehicleMakeModel,
                    p.VehiclePlateNumber,
                    p.ProblemDescription,
                    p.Status,
                    p.AssignedMechanicName,
                    p.CreatedAt,
                    p.CompletedTime
                })
                .ToListAsync();
                
            // Get customer data for AI personalization
            var customerData = new {
                customer.CustomerId,
                customer.FirstName,
                customer.LastName,
                customer.Email,
                customer.PhoneNumber,
                customer.Address,
                customer.Latitude,
                customer.Longitude,
                customer.CreatedAt
            };
            
            return Ok(new { 
                success = true, 
                serviceHistory, 
                userData = customerData
            });
        }
        
        /// <summary>
        /// Creates a new service request
        /// </summary>
        [HttpPost("request")]
        public async Task<IActionResult> CreateServiceRequest([FromBody] ServiceRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid request data" });
            }
            
            try
            {
                // Get customer from session
                var customerEmail = HttpContext.Session.GetString("LoggedInUser");
                if (string.IsNullOrEmpty(customerEmail))
                {
                    return Unauthorized(new { success = false, message = "User not authenticated" });
                }
                
                // Find customer
                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Email == customerEmail);
                    
                if (customer == null)
                {
                    return NotFound(new { success = false, message = "Customer not found" });
                }
                
                // Determine problem category
                string category = model.ProblemCategory;
                if (string.IsNullOrEmpty(category))
                {
                    // Default categorization based on service type
                    category = model.ProviderType == "towTruck" ? "Towing Request" : "General Service";
                }
                
                // Create the problem record
                var problem = new CustomerProblem
                {
                    CustomerId = customer.CustomerId,
                    CustomerName = $"{customer.FirstName} {customer.LastName}",
                    CustomerEmail = customer.Email,
                    CustomerPhone = customer.PhoneNumber,
                    VehicleMakeModel = model.VehicleMakeModel,
                    VehiclePlateNumber = model.VehiclePlateNumber,
                    ProblemDescription = model.ProblemDescription,
                    LocationLatitude = model.Latitude,
                    LocationLongitude = model.Longitude,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };
                
                _context.CustomerProblems.Add(problem);
                await _context.SaveChangesAsync();
                
                // Generate a unique request ID for SignalR
                string requestId = problem.ProblemId.ToString();
                
                // Send real-time notification to nearby providers
                var providersGroup = _hubContext.Clients.Group("providers");
                await Microsoft.AspNetCore.SignalR.ClientProxyExtensions.SendAsync(
                    providersGroup,
                    "ReceiveServiceRequest",
                    requestId,
                    customer.CustomerId.ToString(),
                    model.Latitude,
                    model.Longitude,
                    model.ProviderType,
                    model.IsEmergency);
                
                // Also notify garages about the service request
                var garagesGroup = _hubContext.Clients.Group("garages");
                await Microsoft.AspNetCore.SignalR.ClientProxyExtensions.SendAsync(
                    garagesGroup,
                    "ReceiveServiceRequest",
                    requestId,
                    customer.CustomerId.ToString(),
                    model.Latitude,
                    model.Longitude,
                    model.ProviderType,
                    model.IsEmergency);
                
                return Ok(new { 
                    success = true, 
                    message = model.IsEmergency 
                        ? "Emergency service request sent! A provider will respond shortly." 
                        : "Service request sent successfully!",
                    requestId,
                    problemId = problem.ProblemId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }
        
        /// <summary>
        /// Gets nearby mechanics based on location
        /// </summary>
        [HttpGet("mechanics/nearby")]
        public async Task<IActionResult> GetNearbyMechanics([FromQuery] double lat, [FromQuery] double lng, [FromQuery] double maxDistance = 20.0)
        {
            try
            {
                // Get mechanics from database
                var mechanics = await _context.Mechanics
                    .Where(m => m.IsAvailable && m.IsActive)
                    .Select(m => new {
                        m.MechanicId,
                        Name = $"{m.FirstName} {m.LastName}",
                        m.Email,
                        Phone = m.Phone,
                        m.Latitude,
                        m.Longitude,
                        Rating = 4.5, // Placeholder - would be calculated from ratings
                        Specialization = m.Specialization ?? "General Repairs", // Use mechanic's specialization if available
                        Status = "available"
                    })
                    .ToListAsync();
                
                // Filter by distance (using SQL would be more efficient but for demo purposes this is simpler)
                var nearbyMechanics = mechanics
                    .Select(m => new {
                        Mechanic = m,
                        Distance = CalculateDistance(lat, lng, m.Latitude, m.Longitude)
                    })
                    .Where(m => m.Distance <= maxDistance)
                    .OrderBy(m => m.Distance)
                    .Select(m => new {
                        id = m.Mechanic.MechanicId,
                        name = m.Mechanic.Name,
                        email = m.Mechanic.Email,
                        phone = m.Mechanic.Phone,
                        latitude = m.Mechanic.Latitude,
                        longitude = m.Mechanic.Longitude,
                        rating = m.Mechanic.Rating,
                        specialization = m.Mechanic.Specialization,
                        status = m.Mechanic.Status,
                        distance = Math.Round(m.Distance, 2)
                    })
                    .ToList();
                
                return Ok(nearbyMechanics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }
        
        /// <summary>
        /// Calculates the distance between two coordinates using the Haversine formula
        /// </summary>
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadiusKm = 6371.0;
            
            // Convert degrees to radians
            var dLat = DegreesToRadians(lat2 - lat1);
            var dLon = DegreesToRadians(lon2 - lon1);
            
            // Haversine formula
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return EarthRadiusKm * c;
        }
        
        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }
    }
    
    public class ServiceRequestModel
    {
        public string ProviderType { get; set; } // mechanic or towTruck
        public int? ProviderId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsEmergency { get; set; }
        public string VehicleMakeModel { get; set; }
        public string VehiclePlateNumber { get; set; }
        public string ProblemDescription { get; set; }
        public string ProblemCategory { get; set; }
    }
} 