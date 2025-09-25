using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System.Text.Json;

namespace PickDropVan.Pages
{
    public class CustomerMainModel : PageModel
    {
        private readonly ILogger<CustomerMainModel> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _connectionString = "Server=127.0.0.1;Database=PickDropVan;User=root;Password=root;";
        private readonly IServiceProvider _serviceProvider;

        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string ProfileImageUrl { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public List<ServiceRequest> ActiveRequests { get; set; } = new List<ServiceRequest>();

        public CustomerMainModel(ILogger<CustomerMainModel> logger, IHttpContextAccessor httpContextAccessor, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _serviceProvider = serviceProvider;
        }

        public async Task OnGetAsync()
        {
            // Initialize the page with actual async operations
            await InitializePageDataAsync();
        }

        private async Task InitializePageDataAsync()
        {
            // Simulate loading user preferences or other async operations
            await Task.Delay(100);
        }

        public IActionResult OnGet()
        {
            // Check if the user is logged in as a customer using session
            string userEmail = HttpContext.Session.GetString("LoggedInUser");
            if (string.IsNullOrEmpty(userEmail))
            {
                _logger.LogWarning("User attempted to access CustomerMain without logging in");
                return RedirectToPage("/CustomerLogin");
            }

            try
            {
                // Get customer email from session
                CustomerEmail = userEmail;
                
                // Fetch customer details from database
                var customerDetails = GetCustomerDetails(CustomerEmail);
                if (customerDetails != null)
                {
                    CustomerId = customerDetails.Id;
                    CustomerName = customerDetails.Name;
                    CustomerPhone = customerDetails.Phone;
                    ProfileImageUrl = customerDetails.ProfileImage;
                    
                    // Store these values in session for future use
                    HttpContext.Session.SetInt32("CustomerId", CustomerId);
                    HttpContext.Session.SetString("CustomerName", CustomerName);
                    HttpContext.Session.SetString("CustomerPhone", CustomerPhone);
                    
                    // Fetch active service requests
                    ActiveRequests = GetActiveServiceRequests(CustomerId);
                    
                    // Log successful page load
                    _logger.LogInformation("CustomerMainModel.OnGet: Successfully loaded page for {Email}", CustomerEmail);
                }
                else
                {
                    _logger.LogError("CustomerMainModel.OnGet: Failed to get customer details for {Email}", CustomerEmail);
                    ErrorMessage = "Failed to load your profile. Please try logging in again.";
                    return RedirectToPage("/CustomerLogin");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CustomerMainModel.OnGet for user {Email}", CustomerEmail);
                ErrorMessage = "An error occurred while loading your information.";
            }

            return Page();
        }

        // Method to handle AI scans in simulation mode
        public async Task<IActionResult> OnPostProcessScanAsync([FromBody] ScanRequest request)
        {
            await Task.Delay(500); // Simulate processing time
            
            _logger.LogInformation("Processing scan in simulation mode");
            
            // In simulation mode, return predetermined results
            var results = new
            {
                success = true,
                vehicleType = "Sedan",
                vehicleModel = "Toyota Corolla",
                issues = new[]
                {
                    new { type = "Minor", location = "Front Bumper", description = "Scratch" },
                    new { type = "Moderate", location = "Rear Right Tire", description = "Low pressure" }
                },
                recommendation = "The issues detected are minor. We recommend scheduling a service appointment at your convenience."
            };
            
            return new JsonResult(results);
        }
        
        public async Task<IActionResult> OnGetNearbyServicesAsync(double latitude, double longitude)
        {
            // Simulate fetching nearby services from a database
            await Task.Delay(100);
            
            var result = new
            {
                success = true,
                mechanics = await GetNearbyMechanicsAsync(latitude, longitude),
                towingServices = await GetNearbyTowingServicesAsync(latitude, longitude)
            };
            
            return new JsonResult(result);
        }

        private async Task<object[]> GetNearbyMechanicsAsync(double latitude, double longitude)
        {
            await Task.Delay(50); // Simulate DB query
            return new[]
            {
                new { id = 1, name = "John Smith", latitude = latitude + 0.01, longitude = longitude - 0.005, rating = 4.8 },
                new { id = 2, name = "Jane Doe", latitude = latitude - 0.008, longitude = longitude + 0.01, rating = 4.5 }
            };
        }

        private async Task<object[]> GetNearbyTowingServicesAsync(double latitude, double longitude)
        {
            await Task.Delay(50); // Simulate DB query
            return new[]
            {
                new { id = 3, name = "Express Towing", latitude = latitude + 0.015, longitude = longitude + 0.008, rating = 4.7 }
            };
        }
        
        public async Task<IActionResult> OnGetServiceProviderDetailsAsync(int providerId)
        {
            // Simulate fetching provider details from database
            await Task.Delay(100);
            
            var provider = await GetProviderDetailsAsync(providerId);
            return new JsonResult(new { success = true, provider });
        }

        private async Task<object> GetProviderDetailsAsync(int providerId)
        {
            await Task.Delay(50); // Simulate DB query
            return new
            {
                id = providerId,
                name = providerId == 1 ? "John Smith" : (providerId == 2 ? "Jane Doe" : "Express Towing"),
                type = providerId == 3 ? "towing" : "mechanic",
                rating = providerId == 1 ? 4.8 : (providerId == 2 ? 4.5 : 4.7),
                specialization = providerId == 1 ? "Engine Repairs" : (providerId == 2 ? "Electrical Systems" : null),
                responseTime = providerId == 3 ? "15-20 min" : null,
                available = true,
                phone = providerId == 1 ? "555-123-4567" : (providerId == 2 ? "555-987-6543" : "555-789-0123"),
                distance = providerId == 1 ? 2.3 : (providerId == 2 ? 3.1 : 4.2)
            };
        }
        
        public async Task<IActionResult> OnGetMyRequestsAsync()
        {
            // Simulate fetching requests from database
            await Task.Delay(100);
            
            var requests = await GetUserRequestsAsync();
            return new JsonResult(new { success = true, requests });
        }

        private async Task<object> GetUserRequestsAsync()
        {
            await Task.Delay(50); // Simulate DB query
            return new
            {
                active = new[]
                {
                    new { id = 1, type = "Repair", issue = "Engine Issues", date = DateTime.Now.AddHours(-2), status = "In Progress", providerName = "John Smith" }
                },
                pending = new[]
                {
                    new { id = 2, type = "Repair", issue = "Flat Tire", date = DateTime.Now.AddHours(-1), status = "Pending", providerName = "" }
                },
                completed = new[]
                {
                    new { id = 3, type = "Towing", issue = "Emergency Towing", date = DateTime.Now.AddDays(-2), status = "Completed", providerName = "Express Towing" }
                }
            };
        }

        // Additional handlers with proper async implementation
        public async Task<IActionResult> OnPostSubmitRequestAsync([FromBody] ServiceRequest request)
        {
            await Task.Delay(200); // Simulate request processing
            _logger.LogInformation($"Processing service request for ");
            return new JsonResult(new { success = true, requestId = new Random().Next(100, 999) });
        }

        public async Task<IActionResult> OnPostCancelRequestAsync([FromBody] RequestAction action)
        {
            await Task.Delay(200); // Simulate cancellation processing
            _logger.LogInformation($"Cancelling request {action?.RequestId}");
            return new JsonResult(new { success = true });
        }

        public async Task<IActionResult> OnPostUpdateProfileAsync([FromBody] ProfileUpdate profile)
        {
            await Task.Delay(200); // Simulate profile update
            _logger.LogInformation($"Updating profile for {profile?.Name}");
            return new JsonResult(new { success = true });
        }

        public async Task<IActionResult> OnPostSubmitReviewAsync([FromBody] ReviewSubmission review)
        {
            await Task.Delay(200); // Simulate review submission
            _logger.LogInformation($"Submitting review for request {review?.RequestId} with rating {review?.Rating}");
            return new JsonResult(new { success = true });
        }

        #region Helper Methods

        private CustomerDetails GetCustomerDetails(string email)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, Name, Phone, ProfileImage FROM Customers WHERE Email=@Email";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new CustomerDetails
                            {
                                Id = reader.GetInt32("Id"),
                                Name = reader.GetString("Name"),
                                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? string.Empty : reader.GetString("Phone"),
                                ProfileImage = reader.IsDBNull(reader.GetOrdinal("ProfileImage")) ? string.Empty : reader.GetString("ProfileImage")
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCustomerDetails for email {Email}", email);
            }
            return null;
        }

        private List<ServiceRequest> GetActiveServiceRequests(int customerId)
        {
            var requests = new List<ServiceRequest>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT r.Id, r.Type, r.Status, r.IssueDescription, r.CreatedAt, 
                               IFNULL(m.Name, '') AS ServiceProviderName, IFNULL(m.Phone, '') AS ServiceProviderPhone
                        FROM Requests r
                        LEFT JOIN Mechanics m ON r.MechanicId = m.Id
                        WHERE r.CustomerId = @CustomerId AND r.Status IN ('Pending', 'Accepted', 'In Progress')
                        ORDER BY r.CreatedAt DESC";
                    
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requests.Add(new ServiceRequest
                            {
                                Id = reader.GetInt32("Id"),
                                Type = reader.GetString("Type"),
                                Status = reader.GetString("Status"),
                                Description = reader.IsDBNull(reader.GetOrdinal("IssueDescription")) ? string.Empty : reader.GetString("IssueDescription"),
                                CreatedAt = reader.GetDateTime("CreatedAt"),
                                ServiceProviderName = reader.GetString("ServiceProviderName"),
                                ServiceProviderPhone = reader.GetString("ServiceProviderPhone")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetActiveServiceRequests for customerId {CustomerId}", customerId);
            }
            return requests;
        }

        private dynamic GetNearbyMechanics(double latitude, double longitude)
        {
            // This would be implemented to query the database for nearby mechanics
            // For demonstration purposes, returning mock data
            return new[]
            {
                new { id = 1, name = "John Smith", latitude = latitude + 0.01, longitude = longitude - 0.01, rating = 4.8, specialization = "Engine Repair", available = true },
                new { id = 2, name = "Jane Doe", latitude = latitude - 0.015, longitude = longitude + 0.008, rating = 4.5, specialization = "Electrical Systems", available = true },
                new { id = 3, name = "Robert Johnson", latitude = latitude + 0.02, longitude = longitude + 0.02, rating = 4.9, specialization = "General Mechanic", available = false }
            };
        }

        private dynamic GetNearbyTowingServices(double latitude, double longitude)
        {
            // This would be implemented to query the database for nearby towing services
            // For demonstration purposes, returning mock data
            return new[]
            {
                new { id = 1, name = "Express Towing", latitude = latitude + 0.02, longitude = longitude + 0.01, rating = 4.7, responseTime = "15-20 min", available = true },
                new { id = 2, name = "Quick Tow", latitude = latitude - 0.025, longitude = longitude - 0.02, rating = 4.9, responseTime = "10-15 min", available = true }
            };
        }

        private dynamic GetCustomerServiceHistory(int customerId)
        {
            var history = new List<object>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT r.Id, r.Type, r.Status, r.IssueDescription, r.CreatedAt, r.CompletedAt,
                               IFNULL(m.Name, '') AS ServiceProviderName, IFNULL(rev.Rating, 0) AS Rating
                        FROM Requests r
                        LEFT JOIN Mechanics m ON r.MechanicId = m.Id
                        LEFT JOIN Reviews rev ON r.Id = rev.RequestId
                        WHERE r.CustomerId = @CustomerId
                        ORDER BY r.CreatedAt DESC";
                    
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            history.Add(new
                            {
                                id = reader.GetInt32("Id"),
                                type = reader.GetString("Type"),
                                issue = reader.IsDBNull(reader.GetOrdinal("IssueDescription")) ? "Not specified" : reader.GetString("IssueDescription"),
                                date = reader.GetDateTime("CreatedAt"),
                                completedAt = reader.IsDBNull(reader.GetOrdinal("CompletedAt")) ? (DateTime?)null : reader.GetDateTime("CompletedAt"),
                                status = reader.GetString("Status"),
                                mechanicName = reader.GetString("ServiceProviderName"),
                                rating = reader.GetInt32("Rating")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCustomerServiceHistory for customerId {CustomerId}", customerId);
            }
            
            // If no history found, return empty list instead of placeholder data
            return history;
        }

        private List<ServiceRequest> GetServiceRequestsByStatus(int customerId, string status)
        {
            var requests = new List<ServiceRequest>();
            // Implementation would query the database based on status
            // For illustration, using the same method as active requests
            return GetActiveServiceRequests(customerId);
        }

        private int CreateRepairRequest(int customerId, string vehicleIssue, string description, string imageUrl)
        {
            // This would be implemented to insert a new repair request into the database
            // For demonstration purposes, returning a mock request ID
            return 1001;
        }

        private int CreateTowingRequest(int customerId, double latitude, double longitude, double estimatedFare)
        {
            // This would be implemented to insert a new towing request into the database
            // For demonstration purposes, returning a mock request ID
            return 1002;
        }

        private double CalculateTowingFare(double latitude, double longitude)
        {
            // This would calculate the towing fare based on distance to nearest service
            // For demonstration purposes, returning a fixed fare
            return 45.00;
        }

        private bool CancelServiceRequest(int requestId, int customerId)
        {
            // This would be implemented to cancel a service request in the database
            // For demonstration purposes, returning success
            return true;
        }

        private bool UpdateCustomerProfile(int customerId, string name, string phone, string address, string imageUrl)
        {
            // This would be implemented to update customer profile in the database
            // For demonstration purposes, returning success
            return true;
        }

        private bool SubmitServiceReview(int requestId, int customerId, int rating, string comment)
        {
            // This would be implemented to save a service review in the database
            // For demonstration purposes, returning success
            return true;
        }

        private async Task<string> UploadImageAsync(IFormFile file, string folder)
        {
            // This would be implemented to upload the image to a storage service
            // For demonstration purposes, returning a mock URL
            return $"/images/{folder}/{Guid.NewGuid().ToString()}.jpg";
        }

        private async Task<bool> VerifyAntiForgeryTokenAsync()
        {
            // This would verify the anti-forgery token
            // For demonstration purposes, returning success
            return true;
        }

        private string EncryptData(string data)
        {
            // This would encrypt the data using AES encryption
            // For demonstration purposes, returning the original data
            return data;
        }

        #endregion

        #region Model Classes

        public class CustomerDetails
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string ProfileImage { get; set; } = string.Empty;
        }

        public class ServiceRequest
        {
            public int Id { get; set; }
            public string Type { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public string ServiceProviderName { get; set; } = string.Empty;
            public string ServiceProviderPhone { get; set; } = string.Empty;
        }

        public class AiDetectionResult
        {
            public string Label { get; set; } = string.Empty;
            public float Confidence { get; set; }
            public string Description { get; set; } = string.Empty;
        }

        public class ScanRequest
        {
            public string ImageData { get; set; }
            public string ScanType { get; set; }
        }

        public class RequestAction
        {
            public int RequestId { get; set; }
        }

        public class ProfileUpdate
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
        }

        public class ReviewSubmission
        {
            public int RequestId { get; set; }
            public int Rating { get; set; }
            public string Comment { get; set; }
        }

        #endregion
    }
}
