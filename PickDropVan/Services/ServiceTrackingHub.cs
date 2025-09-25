using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace PickDropVan.Services
{
    public class ServiceTrackingHub : Hub
    {
        private static Dictionary<string, UserConnection> _connections = new Dictionary<string, UserConnection>();
        
        /// <summary>
        /// Registers a connection with user information
        /// </summary>
        public async Task RegisterConnection(string userType, string userId)
        {
            var connectionId = Context.ConnectionId;
            
            // Store connection details
            _connections[connectionId] = new UserConnection
            {
                ConnectionId = connectionId,
                UserType = userType,
                UserId = userId,
                ConnectedAt = DateTime.UtcNow
            };
            
            // Add to user type group for easy broadcasting
            await Groups.AddToGroupAsync(connectionId, userType);
            
            // If this is a mechanic or tow truck, add to providers group
            if (userType == "mechanic" || userType == "towTruck")
            {
                await Groups.AddToGroupAsync(connectionId, "providers");
            }
            
            // If this is a garage, add to garages group
            if (userType == "garage")
            {
                await Groups.AddToGroupAsync(connectionId, "garages");
            }
            
            // Log connection
            await Clients.Caller.SendAsync("ConnectionRegistered", connectionId, DateTime.UtcNow);
        }
        
        /// <summary>
        /// Updates the location of a service provider
        /// </summary>
        public async Task UpdateLocation(double latitude, double longitude)
        {
            var connectionId = Context.ConnectionId;
            
            if (_connections.TryGetValue(connectionId, out var connection))
            {
                // Only allow providers to update location
                if (connection.UserType == "mechanic" || connection.UserType == "towTruck" || connection.UserType == "garage")
                {
                    // Update stored location
                    connection.Latitude = latitude;
                    connection.Longitude = longitude;
                    connection.LastLocationUpdate = DateTime.UtcNow;
                    
                    // Broadcast to interested clients
                    await Clients.Group("customers").SendAsync("ReceiveLocationUpdate", 
                        connection.UserId, connection.UserType, latitude, longitude);
                    
                    // Also broadcast to garages if this is a mechanic
                    if (connection.UserType == "mechanic")
                    {
                        await Clients.Group("garages").SendAsync("ReceiveLocationUpdate", 
                            connection.UserId, connection.UserType, latitude, longitude);
                    }
                }
            }
        }
        
        /// <summary>
        /// Updates the status of a service provider
        /// </summary>
        public async Task UpdateStatus(string status)
        {
            var connectionId = Context.ConnectionId;
            
            if (_connections.TryGetValue(connectionId, out var connection))
            {
                // Only allow providers to update status
                if (connection.UserType == "mechanic" || connection.UserType == "towTruck" || connection.UserType == "garage")
                {
                    // Update stored status
                    connection.Status = status;
                    
                    // Broadcast to interested clients
                    await Clients.Group("customers").SendAsync("ProviderStatusChanged", 
                        connection.UserId, connection.UserType, status);
                    
                    // Also broadcast to garages if this is a mechanic
                    if (connection.UserType == "mechanic")
                    {
                        await Clients.Group("garages").SendAsync("ProviderStatusChanged", 
                            connection.UserId, connection.UserType, status);
                    }
                }
            }
        }
        
        /// <summary>
        /// Sends a service request from a customer to nearby service providers
        /// </summary>
        public async Task SendServiceRequest(string requestId, double latitude, double longitude, string serviceType, bool isEmergency)
        {
            var connectionId = Context.ConnectionId;
            
            if (_connections.TryGetValue(connectionId, out var connection) && connection.UserType == "customer")
            {
                // Find nearby providers
                var nearbyProviders = FindNearbyProviders(latitude, longitude, serviceType, 20.0); // 20km radius
                
                if (nearbyProviders.Any())
                {
                    // Create request group for this specific request
                    var requestGroupName = $"request_{requestId}";
                    
                    // Add customer to request group
                    await Groups.AddToGroupAsync(connectionId, requestGroupName);
                    
                    // Notify each provider
                    foreach (var provider in nearbyProviders)
                    {
                        // Add provider to request group
                        await Groups.AddToGroupAsync(provider.ConnectionId, requestGroupName);
                        
                        // Send notification to provider
                        await Clients.Client(provider.ConnectionId).SendAsync("ReceiveServiceRequest", 
                            requestId, connection.UserId, latitude, longitude, serviceType, isEmergency);
                    }
                    
                    // Confirm to customer that request was sent
                    await Clients.Caller.SendAsync("ServiceRequestSent", requestId, nearbyProviders.Count);
                }
                else
                {
                    // No nearby providers found
                    await Clients.Caller.SendAsync("ServiceRequestFailed", "No service providers found in your area.");
                }
            }
        }
        
        /// <summary>
        /// Allows a service provider to respond to a service request
        /// </summary>
        public async Task RespondToServiceRequest(string requestId, bool accepted, int estimatedMinutes = 0)
        {
            var connectionId = Context.ConnectionId;
            
            if (_connections.TryGetValue(connectionId, out var connection))
            {
                // Only providers can respond
                if (connection.UserType == "mechanic" || connection.UserType == "towTruck")
                {
                    var requestGroupName = $"request_{requestId}";
                    
                    // Notify the request group about the response
                    await Clients.Group(requestGroupName).SendAsync("ServiceRequestResponse", 
                        requestId, connection.UserId, connection.UserType, accepted, estimatedMinutes);
                    
                    if (accepted)
                    {
                        // Update provider status
                        connection.Status = "assigned";
                        
                        // Broadcast status change
                        await Clients.Group("customers").SendAsync("ProviderStatusChanged", 
                            connection.UserId, connection.UserType, "assigned");
                        
                        // Also broadcast to garages if this is a mechanic
                        if (connection.UserType == "mechanic")
                        {
                            await Clients.Group("garages").SendAsync("ProviderStatusChanged", 
                                connection.UserId, connection.UserType, "assigned");
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Sends a direct message between customer and service provider
        /// </summary>
        public async Task SendMessage(string requestId, string message)
        {
            var connectionId = Context.ConnectionId;
            
            if (_connections.TryGetValue(connectionId, out var connection))
            {
                var requestGroupName = $"request_{requestId}";
                
                // Send message to all members of the request group
                await Clients.OthersInGroup(requestGroupName).SendAsync("ReceiveMessage", 
                    requestId, connection.UserId, connection.UserType, message, DateTime.UtcNow);
            }
        }
        
        /// <summary>
        /// Updates service progress
        /// </summary>
        public async Task UpdateServiceProgress(string requestId, string status, string details = null)
        {
            var connectionId = Context.ConnectionId;
            
            if (_connections.TryGetValue(connectionId, out var connection))
            {
                // Only providers can update progress
                if (connection.UserType == "mechanic" || connection.UserType == "towTruck")
                {
                    var requestGroupName = $"request_{requestId}";
                    
                    // Notify the request group about the progress update
                    await Clients.Group(requestGroupName).SendAsync("ServiceProgressUpdated", 
                        requestId, connection.UserId, status, details, DateTime.UtcNow);
                    
                    // If service is completed, update provider status
                    if (status == "completed")
                    {
                        connection.Status = "available";
                        
                        // Broadcast status change
                        await Clients.Group("customers").SendAsync("ProviderStatusChanged", 
                            connection.UserId, connection.UserType, "available");
                        
                        // Also broadcast to garages if this is a mechanic
                        if (connection.UserType == "mechanic")
                        {
                            await Clients.Group("garages").SendAsync("ProviderStatusChanged", 
                                connection.UserId, connection.UserType, "available");
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Called when a connection is terminated
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var connectionId = Context.ConnectionId;
            
            if (_connections.TryGetValue(connectionId, out var connection))
            {
                // Remove from groups
                await Groups.RemoveFromGroupAsync(connectionId, connection.UserType);
                
                if (connection.UserType == "mechanic" || connection.UserType == "towTruck")
                {
                    await Groups.RemoveFromGroupAsync(connectionId, "providers");
                    
                    // Notify interested clients
                    await Clients.Group("customers").SendAsync("ProviderStatusChanged", 
                        connection.UserId, connection.UserType, "offline");
                    
                    // Also notify garages if this is a mechanic
                    if (connection.UserType == "mechanic")
                    {
                        await Clients.Group("garages").SendAsync("ProviderStatusChanged", 
                            connection.UserId, connection.UserType, "offline");
                    }
                }
                
                // If this is a garage, remove from garages group
                if (connection.UserType == "garage")
                {
                    await Groups.RemoveFromGroupAsync(connectionId, "garages");
                }
                
                // Remove the connection
                _connections.Remove(connectionId);
            }
            
            await base.OnDisconnectedAsync(exception);
        }
        
        /// <summary>
        /// Finds nearby service providers based on location and service type
        /// </summary>
        private List<UserConnection> FindNearbyProviders(double latitude, double longitude, string serviceType, double maxDistance)
        {
            // Get all active provider connections
            var activeProviders = _connections.Values
                .Where(c => (c.UserType == "mechanic" || c.UserType == "towTruck") && 
                           c.Status == "available" &&
                           c.Latitude.HasValue && c.Longitude.HasValue)
                .ToList();
            
            // Filter by service type if specified
            if (!string.IsNullOrEmpty(serviceType))
            {
                if (serviceType.ToLower() == "towing")
                {
                    activeProviders = activeProviders.Where(c => c.UserType == "towTruck").ToList();
                }
                else
                {
                    activeProviders = activeProviders.Where(c => c.UserType == "mechanic").ToList();
                }
            }
            
            // Calculate distance and filter by max distance
            return activeProviders
                .Select(p => new {
                    Provider = p,
                    Distance = CalculateDistance(latitude, longitude, p.Latitude.Value, p.Longitude.Value)
                })
                .Where(pd => pd.Distance <= maxDistance)
                .OrderBy(pd => pd.Distance)
                .Select(pd => pd.Provider)
                .ToList();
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
    
    /// <summary>
    /// Represents a connected user
    /// </summary>
    public class UserConnection
    {
        public string ConnectionId { get; set; }
        public string UserType { get; set; }
        public string UserId { get; set; }
        public DateTime ConnectedAt { get; set; }
        public DateTime? LastLocationUpdate { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Status { get; set; } = "available";
    }
} 