using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace PickDropVan.Pages
{
    public class CustomerLoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        public string LoginErrorMessage { get; set; } = "";

        private string connectionString = "Server=127.0.0.1;Database=PickDropVan;User=root;Password=root;";

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (AuthenticateUser(Email, Password))
            {
                
                Console.WriteLine($"Login successful for {Email}, redirecting to CustomerMain directly");
                
                // Redirect directly to the main page instead of loading page
                return RedirectToPage("/CustomerMain");
            }
            else
            {
                LoginErrorMessage = "Invalid username or password.";
                return Page();
            }

        }

        private bool AuthenticateUser(string email, string password)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Using the correct column name (Password1)
                    string query = "SELECT COUNT(1) FROM Customers WHERE Email=@Email AND Password1=@Password";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    // Correctly defining parameters
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count == 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Authentication error: {ex.Message}");
                return false;
            }
        }
    }
}
