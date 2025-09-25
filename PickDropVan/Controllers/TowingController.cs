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
    public class TowingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ServiceTrackingHub> _hubContext;
        
        public TowingController(ApplicationDbContext context, IHubContext<ServiceTrackingHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
        
        /// <summary>
        /// Gets nearby tow trucks based on location
        /// </summary>
        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbyTowTrucks([FromQuery] double lat, [FromQuery] double lng, [FromQuery] double maxDistance = 30.0)
        {
            try
            {
                // In a real application, we would have a separate TowTruck entity
                // For this demo, we'll use garages that offer towing services
                var towTrucks = await _context.Garages
                    .Where(g => g.OffersTowing && g.Latitude.HasValue && g.Longitude.HasValue)
                    .Select(g => new {
                        g.GarageId,
                        Name = g.Name,
                        Email = g.Email,
                        Phone = g.PhoneNumber,
                        g.Latitude,
                        g.Longitude,
                        Rating = 4.7, // Placeholder - would be calculated from ratings
                        Status = "available"
                    })
                    .ToListAsync();
                
                // Filter by distance
                var nearbyTowTrucks = towTrucks
                    .Select(t => new {
                        TowTruck = t,
                        Distance = CalculateDistance(lat, lng, t.Latitude.Value, t.Longitude.Value)
                    })
                    .Where(t => t.Distance <= maxDistance)
                    .OrderBy(t => t.Distance)
                    .Select(t => new {
                        id = t.TowTruck.GarageId,
                        name = t.TowTruck.Name,
                        email = t.TowTruck.Email,
                        phone = t.TowTruck.Phone,
                        latitude = t.TowTruck.Latitude,
                        longitude = t.TowTruck.Longitude,
                        rating = t.TowTruck.Rating,
                        status = t.TowTruck.Status,
                        distance = Math.Round(t.Distance, 2),
                        estimatedArrivalMinutes = CalculateEstimatedArrival(t.Distance)
                    })
                    .ToList();
                
                return Ok(nearbyTowTrucks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }
        
        /// <summary>
        /// Handles emergency towing requests with priority logic
        /// </summary>
        [HttpPost("emergency")]
        public async Task<IActionResult> RequestEmergencyTowing([FromBody] EmergencyTowingRequest request)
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
                
                // Create towing request
                var towingRequest = new TowingRequest
                {
                    CustomerId = customer.CustomerId,
                    CustomerName = $"{customer.FirstName} {customer.LastName}",
                    CustomerEmail = customer.Email,
                    CustomerPhone = customer.PhoneNumber,
                    LocationLatitude = request.Latitude,
                    LocationLongitude = request.Longitude,
                    Status = "Pending",
                    IsEmergency = true,
                    CreatedAt = DateTime.UtcNow
                };
                
                _context.TowingRequests.Add(towingRequest);
                await _context.SaveChangesAsync();
                
                // Also create a customer problem record for tracking
                var problem = new CustomerProblem
                {
                    CustomerId = customer.CustomerId,
                    CustomerName = $"{customer.FirstName} {customer.LastName}",
                    CustomerEmail = customer.Email,
                    CustomerPhone = customer.PhoneNumber,
                    VehicleMakeModel = request.VehicleMakeModel ?? "Not specified",
                    VehiclePlateNumber = request.VehiclePlateNumber ?? "Not specified",
                    ProblemDescription = "Emergency Towing Request",
                    LocationLatitude = request.Latitude,
                    LocationLongitude = request.Longitude,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };
                
                _context.CustomerProblems.Add(problem);
                await _context.SaveChangesAsync();
                
                // Find the nearest tow truck
                var nearestTowTruck = await FindNearestTowTruck(request.Latitude, request.Longitude);
                
                // If we found a tow truck, assign it
                if (nearestTowTruck != null)
                {
                    // Update towing request with assigned tow truck
                    towingRequest.AssignedGarageId = nearestTowTruck.GarageId;
                    towingRequest.AssignedGarageName = nearestTowTruck.Name;
                    towingRequest.Status = "Assigned";
                    towingRequest.AssignedTime = DateTime.UtcNow;
                    
                    // Update customer problem record
                    problem.Status = "Assigned";
                    problem.AssignedMechanicId = null; // Not assigned to a mechanic
                    problem.AssignedMechanicName = nearestTowTruck.Name + " (Tow)";
                    problem.AssignedTime = DateTime.UtcNow;
                    
                    await _context.SaveChangesAsync();
                    
                    // Send real-time notification to the assigned tow truck
                    string requestId = towingRequest.TowingRequestId.ToString();
                    var clients = _hubContext.Clients.Group("providers");
                    await Microsoft.AspNetCore.SignalR.ClientProxyExtensions.SendAsync(
                        clients,
                        "EmergencyTowingAssigned",
                        requestId,
                        nearestTowTruck.GarageId.ToString(),
                        customer.CustomerId.ToString(),
                        request.Latitude,
                        request.Longitude);
                    
                    // Notify the customer
                    string estimatedTime = CalculateEstimatedArrival(nearestTowTruck.Distance) + " minutes";
                    
                    return Ok(new { 
                        success = true, 
                        message = $"Emergency tow truck assigned! {nearestTowTruck.Name} will arrive in approximately {estimatedTime}.",
                        requestId = towingRequest.TowingRequestId,
                        problemId = problem.ProblemId,
                        towTruckId = nearestTowTruck.GarageId,
                        towTruckName = nearestTowTruck.Name,
                        estimatedArrival = estimatedTime
                    });
                }
                else
                {
                    // No tow truck available - notifying all providers
                    var providersClients = _hubContext.Clients.Group("providers");
                    await Microsoft.AspNetCore.SignalR.ClientProxyExtensions.SendAsync(
                        providersClients,
                        "EmergencyTowingRequest",
                        towingRequest.TowingRequestId.ToString(),
                        customer.CustomerId.ToString(),
                        request.Latitude,
                        request.Longitude);
                    
                    return Ok(new { 
                        success = true, 
                        message = "Emergency towing request sent to all nearby providers. Someone will respond shortly.",
                        requestId = towingRequest.TowingRequestId,
                        problemId = problem.ProblemId
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }
        
        /// <summary>
        /// Finds the nearest available tow truck
        /// </summary>
        private async Task<dynamic> FindNearestTowTruck(double latitude, double longitude)
        {
            try
            {
                var garages = await _context.Garages
                    .Where(g => g.OffersTowing && g.Latitude.HasValue && g.Longitude.HasValue)
                    .ToListAsync();
                    
                // Calculate distances and find the nearest
                var nearestTowTruck = garages
                    .Select(g => new {
                        Garage = g,
                        Distance = CalculateDistance(latitude, longitude, g.Latitude.Value, g.Longitude.Value)
                    })
                    .OrderBy(g => g.Distance)
                    .FirstOrDefault();
                
                if (nearestTowTruck != null)
                {
                    return new {
                        GarageId = nearestTowTruck.Garage.GarageId,
                        Name = nearestTowTruck.Garage.Name,
                        Distance = nearestTowTruck.Distance
                    };
                }
                
                return null;
            }
            catch
            {
                return null;
            }
        }
        
        /// <summary>
        /// Calculates estimated arrival time in minutes based on distance
        /// </summary>
        private int CalculateEstimatedArrival(double distanceKm)
        {
            // Simple calculation assuming average speed of 40 km/h for urban areas
            // In a real app, this would use traffic data and routing services
            const double averageSpeedKmh = 40.0;
            int minutes = (int)Math.Ceiling(distanceKm / averageSpeedKmh * 60);
            
            // Add a small buffer for preparation time
            minutes += 5;
            
            return minutes;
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
    
    public class EmergencyTowingRequest
    {
        public int? TowTruckId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string VehicleMakeModel { get; set; }
        public string VehiclePlateNumber { get; set; }
    }
} 