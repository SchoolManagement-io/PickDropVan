using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System;
using Microsoft.AspNetCore.Http;

namespace PickDropVan.Pages
{
    public class CustomerSignUpModel : PageModel
    {
        private string connectionString = "Server=127.0.0.1;Database=PickDropVan;User=root;Password=root;";

        [BindProperty]
        public string FullName { get; set; } = "";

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

        public void OnGet() { }

        public IActionResult OnPost()
        {
            try
            {
                // Reset validation errors
                EmailErr = null;
                PasswordErr = null;
                ConfirmPasswordErr = null;

                if (string.IsNullOrEmpty(FullName) || string.IsNullOrEmpty(Email) ||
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
                    string query = "INSERT INTO Customers (CustomerName, Email, Password1) VALUES (@CustomerName, @Email, @Password);";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerName", FullName);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Password", Password);

                        cmd.ExecuteNonQuery();
                    }
                    
                    // Get the customer ID for the newly created customer
                    string idQuery = "SELECT id FROM Customers WHERE Email = @Email";
                    using (MySqlCommand cmd = new MySqlCommand(idQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", Email);
                        var customerId = cmd.ExecuteScalar()?.ToString();
                        
                        // Set session variables after successful signup
                        HttpContext.Session.SetString("IsLoggedIn", "true");
                        HttpContext.Session.SetString("UserType", "Customer");
                        HttpContext.Session.SetString("LoggedInUser", Email);
                        
                        if (!string.IsNullOrEmpty(customerId))
                        {
                            HttpContext.Session.SetString("CustomerId", customerId);
                        }
                    }
                }

                // Redirect directly to CustomerMain instead of login page
                return RedirectToPage("/CustomerMain");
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