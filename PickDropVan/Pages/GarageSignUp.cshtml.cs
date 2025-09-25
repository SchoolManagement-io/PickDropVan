using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System;
using Microsoft.AspNetCore.Http;

namespace PickDropVan.Pages
{
    public class GarageSignUpModel : PageModel
    {
        [BindProperty]
        public string GarageName { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Profile { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        [BindProperty]
        public string ConfirmPassword { get; set; } = "";

        public string LoginErrorMessage { get; set; } = "";
        public string EmailErr { get; set; }
        public string PasswordErr { get; set; }
        public string ConfirmPasswordErr { get; set; }
        public string ProfileErr { get; set; }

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
                ProfileErr = null;
                
                if (string.IsNullOrEmpty(GarageName) || string.IsNullOrEmpty(Email) ||
                    string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(ConfirmPassword) ||
                    string.IsNullOrEmpty(Profile))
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
                    string query = "INSERT INTO Garages (GarageName, Email, Profile, Password1) VALUES (@GarageName, @Email, @Profile, @Password);";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@GarageName", GarageName);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Profile", Profile);
                        cmd.Parameters.AddWithValue("@Password", Password);

                        cmd.ExecuteNonQuery();
                    }
                    
                    // Get the garage ID for the newly created garage
                    string idQuery = "SELECT id FROM Garages WHERE Email = @Email";
                    using (MySqlCommand cmd = new MySqlCommand(idQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", Email);
                        var garageId = cmd.ExecuteScalar()?.ToString();
                        
                        // Set session variables after successful signup
                        HttpContext.Session.SetString("IsLoggedIn", "true");
                        HttpContext.Session.SetString("UserType", "Garage");
                        HttpContext.Session.SetString("LoggedInUser", Email);
                        
                        if (!string.IsNullOrEmpty(garageId))
                        {
                            HttpContext.Session.SetString("GarageId", garageId);
                        }
                    }
                }

                // Redirect directly to GarageMain instead of login page
                return RedirectToPage("/GarageMain");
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
