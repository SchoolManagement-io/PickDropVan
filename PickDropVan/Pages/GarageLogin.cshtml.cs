using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace PickDropVan.Pages
{
    public class GarageLoginModel : PageModel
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
                string garageId = AuthenticateUser(Email, Password);
                if (!string.IsNullOrEmpty(garageId))
                {
                    // Set session variables
                    HttpContext.Session.SetString("IsLoggedIn", "true");
                    HttpContext.Session.SetString("UserType", "Garage");
                    HttpContext.Session.SetString("GarageId", garageId);
                    HttpContext.Session.SetString("LoggedInUser", Email);
                    
                    // Redirect directly to garage main page
                    return RedirectToPage("/GarageMain");
                }
                else
                {
                    LoginErrorMessage = "Invalid email or password.";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                LoginErrorMessage = "Error: " + ex.Message;
                return Page();
            }
        }

        private string AuthenticateUser(string email, string password)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id FROM Garages WHERE Email=@Email AND Password1=@Password";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    
                    var result = cmd.ExecuteScalar();
                    return result?.ToString();
                }
            }
        }
    }
}
