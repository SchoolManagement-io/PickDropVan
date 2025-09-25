using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace PickDropVan.Pages
{
    public class GarageMainModel : PageModel
    {
        public string GarageName { get; set; } = "";
        public string GarageEmail { get; set; } = "";
        public int GarageId { get; set; }
        public string Profile { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        // Lists for the dashboard
        public List<Dictionary<string, object>> ServiceRequests { get; set; } = new List<Dictionary<string, object>>();
        public List<Dictionary<string, object>> TowingRequests { get; set; } = new List<Dictionary<string, object>>();
        public List<Dictionary<string, object>> ActiveServices { get; set; } = new List<Dictionary<string, object>>();
        public List<Dictionary<string, object>> Mechanics { get; set; } = new List<Dictionary<string, object>>();

        private string connectionString = "Server=127.0.0.1;Database=PickDropVan;User=root;Password=root;";

        public IActionResult OnGet()
        {
            var loggedInUser = HttpContext.Session.GetString("LoggedInUser");
            string garageIdStr = HttpContext.Session.GetString("GarageId");
            
            if (string.IsNullOrEmpty(loggedInUser) || string.IsNullOrEmpty(garageIdStr))
            {
                return RedirectToPage("/GarageLogin");
            }

            try 
            {
                GarageId = Convert.ToInt32(garageIdStr);
                
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Get garage info
                    string query = "SELECT id, GarageName, Email, Profile FROM Garages WHERE id=@GarageId";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@GarageId", GarageId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            GarageName = reader["GarageName"].ToString();
                            GarageEmail = reader["Email"].ToString();
                            Profile = reader["Profile"].ToString();
                        }
                        else
                        {
                            return RedirectToPage("/GarageLogin");
                        }
                    }
                    
                    // Get service requests
                    string requestsQuery = "SELECT * FROM ServiceRequests WHERE GarageId=@GarageId AND Status='Pending'";
                    MySqlCommand requestsCmd = new MySqlCommand(requestsQuery, conn);
                    requestsCmd.Parameters.AddWithValue("@GarageId", GarageId);
                    
                    using (var reader = requestsCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var request = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                request.Add(reader.GetName(i), reader.GetValue(i));
                            }
                            ServiceRequests.Add(request);
                        }
                    }
                    
                    // Get towing requests
                    string towingQuery = "SELECT * FROM TowingRequests WHERE GarageId=@GarageId AND Status='Pending'";
                    MySqlCommand towingCmd = new MySqlCommand(towingQuery, conn);
                    towingCmd.Parameters.AddWithValue("@GarageId", GarageId);
                    
                    using (var reader = towingCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var request = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                request.Add(reader.GetName(i), reader.GetValue(i));
                            }
                            TowingRequests.Add(request);
                        }
                    }
                    
                    // Get active services
                    string servicesQuery = "SELECT * FROM ActiveServices WHERE GarageId=@GarageId";
                    MySqlCommand servicesCmd = new MySqlCommand(servicesQuery, conn);
                    servicesCmd.Parameters.AddWithValue("@GarageId", GarageId);
                    
                    using (var reader = servicesCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var service = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                service.Add(reader.GetName(i), reader.GetValue(i));
                            }
                            ActiveServices.Add(service);
                        }
                    }
                    
                    // Get mechanics for this garage
                    string mechanicsQuery = "SELECT * FROM Mechanics WHERE GarageId=@GarageId";
                    MySqlCommand mechanicsCmd = new MySqlCommand(mechanicsQuery, conn);
                    mechanicsCmd.Parameters.AddWithValue("@GarageId", GarageId);
                    
                    using (var reader = mechanicsCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var mechanic = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                mechanic.Add(reader.GetName(i), reader.GetValue(i));
                            }
                            Mechanics.Add(mechanic);
                        }
                    }
                }
                
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Database error: {ex.Message}";
                return Page();
            }
        }

        public IActionResult OnPostAcceptServiceRequestAsync(int serviceRequestId, int mechanicId)
        {
            try
            {
                string garageIdStr = HttpContext.Session.GetString("GarageId");
                if (string.IsNullOrEmpty(garageIdStr))
                {
                    return new JsonResult(new { success = false, message = "Not authenticated" });
                }
                
                int garageId = Convert.ToInt32(garageIdStr);
                
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // First validate the mechanic belongs to this garage
                    string mechanicQuery = "SELECT MechanicName FROM Mechanics WHERE id=@MechanicId AND GarageId=@GarageId";
                    MySqlCommand mechanicCmd = new MySqlCommand(mechanicQuery, conn);
                    mechanicCmd.Parameters.AddWithValue("@MechanicId", mechanicId);
                    mechanicCmd.Parameters.AddWithValue("@GarageId", garageId);
                    
                    var mechanicName = mechanicCmd.ExecuteScalar()?.ToString();
                    
                    if (string.IsNullOrEmpty(mechanicName))
                    {
                        return new JsonResult(new { success = false, message = "Invalid mechanic selection" });
                    }
                    
                    // Get the service request details
                    string getRequestQuery = "SELECT * FROM ServiceRequests WHERE id=@RequestId AND GarageId=@GarageId";
                    MySqlCommand getCmd = new MySqlCommand(getRequestQuery, conn);
                    getCmd.Parameters.AddWithValue("@RequestId", serviceRequestId);
                    getCmd.Parameters.AddWithValue("@GarageId", garageId);
                    
                    Dictionary<string, object> requestDetails = null;
                    
                    using (var reader = getCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            requestDetails = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                requestDetails.Add(reader.GetName(i), reader.GetValue(i));
                            }
                        }
                    }
                    
                    if (requestDetails == null)
                    {
                        return new JsonResult(new { success = false, message = "Service request not found" });
                    }
                    
                    // Create active service entry
                    string createActiveQuery = @"
                        INSERT INTO ActiveServices (
                            CustomerId, CustomerName, CustomerEmail, CustomerPhone,
                            GarageId, GarageName, MechanicId, MechanicName,
                            VehicleInfo, ProblemDescription, Status, StartedAt
                        ) VALUES (
                            @CustomerId, @CustomerName, @CustomerEmail, @CustomerPhone,
                            @GarageId, @GarageName, @MechanicId, @MechanicName,
                            @VehicleInfo, @ProblemDescription, 'In Progress', NOW()
                        )";
                    
                    MySqlCommand createCmd = new MySqlCommand(createActiveQuery, conn);
                    createCmd.Parameters.AddWithValue("@CustomerId", requestDetails["CustomerId"]);
                    createCmd.Parameters.AddWithValue("@CustomerName", requestDetails["CustomerName"]);
                    createCmd.Parameters.AddWithValue("@CustomerEmail", requestDetails["CustomerEmail"]);
                    createCmd.Parameters.AddWithValue("@CustomerPhone", requestDetails["CustomerPhone"]);
                    createCmd.Parameters.AddWithValue("@GarageId", garageId);
                    createCmd.Parameters.AddWithValue("@GarageName", GarageName);
                    createCmd.Parameters.AddWithValue("@MechanicId", mechanicId);
                    createCmd.Parameters.AddWithValue("@MechanicName", mechanicName);
                    createCmd.Parameters.AddWithValue("@VehicleInfo", requestDetails["VehicleInfo"]);
                    createCmd.Parameters.AddWithValue("@ProblemDescription", requestDetails["ProblemDescription"]);
                    
                    createCmd.ExecuteNonQuery();
                    
                    // Update service request status
                    string updateStatusQuery = "UPDATE ServiceRequests SET Status='Accepted', MechanicId=@MechanicId WHERE id=@RequestId";
                    MySqlCommand updateCmd = new MySqlCommand(updateStatusQuery, conn);
                    updateCmd.Parameters.AddWithValue("@MechanicId", mechanicId);
                    updateCmd.Parameters.AddWithValue("@RequestId", serviceRequestId);
                    updateCmd.ExecuteNonQuery();
                }
                
                return new JsonResult(new { success = true, message = "Service request assigned successfully" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        public IActionResult OnPostAddMechanicAsync(string mechanicName, string email, string password)
        {
            try
            {
                string garageIdStr = HttpContext.Session.GetString("GarageId");
                if (string.IsNullOrEmpty(garageIdStr))
                {
                    return new JsonResult(new { success = false, message = "Not authenticated" });
                }
                
                int garageId = Convert.ToInt32(garageIdStr);
                
                // Validate input
                if (string.IsNullOrEmpty(mechanicName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    return new JsonResult(new { success = false, message = "Please fill in all required fields" });
                }
                
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Check if email already exists
                    string checkQuery = "SELECT COUNT(1) FROM Mechanics WHERE Email=@Email";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Email", email);
                    
                    int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (existingCount > 0)
                    {
                        return new JsonResult(new { success = false, message = "Email already in use" });
                    }
                    
                    // Create new mechanic
                    string insertQuery = "INSERT INTO Mechanics (MechanicName, Email, Password1, GarageId) VALUES (@MechanicName, @Email, @Password, @GarageId)";
                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@MechanicName", mechanicName);
                    insertCmd.Parameters.AddWithValue("@Email", email);
                    insertCmd.Parameters.AddWithValue("@Password", password);
                    insertCmd.Parameters.AddWithValue("@GarageId", garageId);
                    
                    insertCmd.ExecuteNonQuery();
                }
                
                return new JsonResult(new { success = true, message = "Mechanic added successfully" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }
    }
} 