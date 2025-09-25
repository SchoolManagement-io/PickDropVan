using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System;
using Microsoft.AspNetCore.Http;

namespace PickDropVan.Pages
{
    public class MechanicSignUpModel : PageModel
    {
        [BindProperty]
        public string MechanicName { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        [BindProperty]
        public string ConfirmPassword { get; set; } = "";

        public string LoginErrorMessage { get; set; } = "";
        public string EmailErr { get; set; }
        public string PasswordErr { get; set; }
        public string ConfirmPasswordErr { get; set; }

        private string connectionString = "Server=127.0.0.1;Database=PickDropVan;User=root;Password=root;";

        public void OnGet() { }

        public IActionResult OnPost()
        {
            try
            {
                // Reset validation errors
                EmailErr = null;
                PasswordErr = null;
                ConfirmPasswordErr = null;
                
                if (string.IsNullOrEmpty(MechanicName) || string.IsNullOrEmpty(Email) || 
                    string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(ConfirmPassword))
                {
                    LoginErrorMessage = "Please fill in all required fields.";
                    return Page();
                }

                if (ConfirmPassword != Password)
                {
                    ConfirmPasswordErr = "Confirm Password does not match.";
                    return Page();
                }

                if (EmailExists(Email))
                {
                    EmailErr = "Email already exists.";
                    return Page();
                }

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Mechanics (MechanicName, Email, Password1) VALUES (@MechanicName, @Email, @Password);";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MechanicName", MechanicName);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Password", Password);

                        cmd.ExecuteNonQuery();
                    }
                    
                    // Get the mechanic ID for the newly created mechanic
                    string idQuery = "SELECT id FROM Mechanics WHERE Email = @Email";
                    using (MySqlCommand cmd = new MySqlCommand(idQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", Email);
                        var mechanicId = cmd.ExecuteScalar()?.ToString();
                        
                        // Set session variables after successful signup
                        HttpContext.Session.SetString("IsLoggedIn", "true");
                        HttpContext.Session.SetString("UserType", "Mechanic");
                        HttpContext.Session.SetString("LoggedInUser", Email);
                        
                        if (!string.IsNullOrEmpty(mechanicId))
                        {
                            HttpContext.Session.SetString("MechanicId", mechanicId);
                        }
                    }
                }

                // Redirect directly to MechanicMain instead of login page
                return RedirectToPage("/MechanicMain");
            }
            catch (Exception ex)
            {
                LoginErrorMessage = "Error: " + ex.Message;
                return Page();
            }
        }

        private bool EmailExists(string email)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT (SELECT COUNT(*) FROM Garages WHERE Email = @Email) + (SELECT COUNT(*) FROM Mechanics WHERE Email = @Email) + (SELECT COUNT(*) FROM Customers WHERE Email = @Email)";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email check error: {ex.Message}");
                return false;
            }
        }
    }
}