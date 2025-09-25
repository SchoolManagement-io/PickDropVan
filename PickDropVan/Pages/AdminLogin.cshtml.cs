using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace PickDropVan.Pages
{
    public class AdminLoginModel : PageModel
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
            try
            {
                if (AuthenticateUser(Email, Password))
                {
                    // Set session variables for authentication
                    HttpContext.Session.SetString("IsLoggedIn", "true");
                    HttpContext.Session.SetString("UserType", "Admin");
                    HttpContext.Session.SetString("LoggedInUser", Email);
                    
                    // Redirect directly to admin panel
                    return RedirectToPage("/AdminPanel");
                }
                else
                {
                    LoginErrorMessage = "Invalid username or password.";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                LoginErrorMessage = "Error: " + ex.Message;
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
                    // Fix query to use Password1 instead of Password
                    string query = "SELECT COUNT(1) FROM Admins WHERE Email=@Email AND Password1=@Password";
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
