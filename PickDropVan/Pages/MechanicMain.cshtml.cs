using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace PickDropVan.Pages
{
    public class MechanicMainModel : PageModel
    {
        public string MechanicName { get; set; } = "";
        public string MechanicEmail { get; set; } = "";
        public int MechanicId { get; set; }
        public string ErrorMessage { get; set; } = "";

        // List of service requests
        public List<Dictionary<string, object>> ServiceRequests { get; set; } = new List<Dictionary<string, object>>();
        
        // List of active services
        public List<Dictionary<string, object>> ActiveServices { get; set; } = new List<Dictionary<string, object>>();

        private string connectionString = "Server=127.0.0.1;Database=PickDropVan;User=root;Password=root;";

        public IActionResult OnGet()
        {
            var loggedInUser = HttpContext.Session.GetString("LoggedInUser");
            string mechanicIdStr = HttpContext.Session.GetString("MechanicId");
            
            if (string.IsNullOrEmpty(loggedInUser) || string.IsNullOrEmpty(mechanicIdStr))
            {
                return RedirectToPage("/MechanicLogin");
            }

            try 
            {
                MechanicId = Convert.ToInt32(mechanicIdStr);
                
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Get mechanic info
                    string query = "SELECT id, MechanicName, Email FROM Mechanics WHERE id=@MechanicId";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MechanicId", MechanicId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            MechanicName = reader["MechanicName"].ToString();
                            MechanicEmail = reader["Email"].ToString();
                        }
                        else
                        {
                            return RedirectToPage("/MechanicLogin");
                        }
                    }
                    
                    // Get service requests
                    string requestsQuery = "SELECT * FROM ServiceRequests WHERE MechanicId=@MechanicId AND Status='Pending'";
                    MySqlCommand requestsCmd = new MySqlCommand(requestsQuery, conn);
                    requestsCmd.Parameters.AddWithValue("@MechanicId", MechanicId);
                    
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
                    
                    // Get active services
                    string servicesQuery = "SELECT * FROM ActiveServices WHERE MechanicId=@MechanicId";
                    MySqlCommand servicesCmd = new MySqlCommand(servicesQuery, conn);
                    servicesCmd.Parameters.AddWithValue("@MechanicId", MechanicId);
                    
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
                }
                
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Database error: {ex.Message}";
                return Page();
            }
        }

        public IActionResult OnPostAcceptServiceAsync(int serviceRequestId)
        {
            try
            {
                string mechanicIdStr = HttpContext.Session.GetString("MechanicId");
                if (string.IsNullOrEmpty(mechanicIdStr))
                {
                    return new JsonResult(new { success = false, message = "Not authenticated" });
                }
                
                int mechanicId = Convert.ToInt32(mechanicIdStr);
                
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // First get the service request details
                    string getRequestQuery = "SELECT * FROM ServiceRequests WHERE id=@RequestId";
                    MySqlCommand getCmd = new MySqlCommand(getRequestQuery, conn);
                    getCmd.Parameters.AddWithValue("@RequestId", serviceRequestId);
                    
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
                            MechanicId, MechanicName, VehicleInfo, ProblemDescription,
                            Status, StartedAt
                        ) VALUES (
                            @CustomerId, @CustomerName, @CustomerEmail, @CustomerPhone,
                            @MechanicId, @MechanicName, @VehicleInfo, @ProblemDescription,
                            'In Progress', NOW()
                        )";
                    
                    MySqlCommand createCmd = new MySqlCommand(createActiveQuery, conn);
                    createCmd.Parameters.AddWithValue("@CustomerId", requestDetails["CustomerId"]);
                    createCmd.Parameters.AddWithValue("@CustomerName", requestDetails["CustomerName"]);
                    createCmd.Parameters.AddWithValue("@CustomerEmail", requestDetails["CustomerEmail"]);
                    createCmd.Parameters.AddWithValue("@CustomerPhone", requestDetails["CustomerPhone"]);
                    createCmd.Parameters.AddWithValue("@MechanicId", mechanicId);
                    createCmd.Parameters.AddWithValue("@MechanicName", MechanicName);
                    createCmd.Parameters.AddWithValue("@VehicleInfo", requestDetails["VehicleInfo"]);
                    createCmd.Parameters.AddWithValue("@ProblemDescription", requestDetails["ProblemDescription"]);
                    
                    createCmd.ExecuteNonQuery();
                    
                    // Update service request status
                    string updateStatusQuery = "UPDATE ServiceRequests SET Status='Accepted' WHERE id=@RequestId";
                    MySqlCommand updateCmd = new MySqlCommand(updateStatusQuery, conn);
                    updateCmd.Parameters.AddWithValue("@RequestId", serviceRequestId);
                    updateCmd.ExecuteNonQuery();
                }
                
                return new JsonResult(new { success = true, message = "Service request accepted successfully" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        public IActionResult OnPostCompleteServiceAsync(int activeServiceId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    
                    // Update active service status
                    string updateStatusQuery = "UPDATE ActiveServices SET Status='Completed', CompletedAt=NOW() WHERE id=@ServiceId";
                    MySqlCommand updateCmd = new MySqlCommand(updateStatusQuery, conn);
                    updateCmd.Parameters.AddWithValue("@ServiceId", activeServiceId);
                    updateCmd.ExecuteNonQuery();
                }
                
                return new JsonResult(new { success = true, message = "Service completed successfully" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }
    }
}
