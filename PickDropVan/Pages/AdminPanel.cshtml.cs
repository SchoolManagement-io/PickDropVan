using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace PickDropVan.Pages
{
    public class AdminPanelModel : PageModel
    {
        private string connectionString = "Server=127.0.0.1;Database=PickDropVan;User=root;Password=root;";
        private readonly IConfiguration _configuration;
        public AdminPanelModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Customer> Customers { get; private set; } = new List<Customer>();
        public List<Mechanic> Mechanics { get; private set; } = new List<Mechanic>();
        public List<Garage> Garages { get; private set; } = new List<Garage>();

        [BindProperty]
        public Customer Customer { get; set; }
        [BindProperty]
        public Mechanic Mechanic { get; set; }
        [BindProperty]
        public Garage Garage { get; set; }

        public void OnGet()
        {
            LoadCustomers();
            LoadMechanics();
            LoadGarages();
        }

        public void OnGetEditCustomer(int id)
        {
            Customer = GetEntry<Customer>("Customers", new[] { "Id", "CustomerName", "Email", "Password1" }, id);
            LoadCustomers();
            if (Mechanics.Count == 0) LoadMechanics();
            if (Garages.Count == 0) LoadGarages();
        }

        public void OnGetEditMechanic(int id)
        {
            Mechanic = GetEntry<Mechanic>("Mechanics", new[] { "Id", "MechanicName", "Email", "Password1" }, id);
            LoadMechanics();
            if (Customers.Count == 0) LoadCustomers();
            if (Garages.Count == 0) LoadGarages();
        }

        public void OnGetEditGarage(int id)
        {
            Garage = GetEntry<Garage>("Garages", new[] { "Id", "GarageName", "Email", "Profile", "Password1" }, id);
            LoadGarages();
            if (Customers.Count == 0) LoadCustomers();
            if (Mechanics.Count == 0) LoadMechanics();
        }

        private T GetEntry<T>(string tableName, string[] fields, int id) where T : new()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var query = $"SELECT {string.Join(",", fields)} FROM {tableName} WHERE Id = @Id";
                using var command = new MySqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var entry = new T();
                    foreach (var field in fields)
                    {
                        var prop = typeof(T).GetProperty(field);
                        if (prop != null && !reader.IsDBNull(reader.GetOrdinal(field)))
                        {
                            prop.SetValue(entry, reader[field]);
                        }
                    }
                    return entry;
                }
            }
            return default;
        }

        public void OnPostUpdateCustomer()
        {
            UpdateEntry("Customers", new[] { "CustomerName", "Email", "Password1" },
                new object[] { Customer.CustomerName, Customer.Email, Customer.Password1 }, Customer.Id);
            LoadCustomers();
            if (Mechanics.Count == 0) LoadMechanics();
            if (Garages.Count == 0) LoadGarages();
        }

        public void OnPostUpdateMechanic()
        {
            UpdateEntry("Mechanics", new[] { "MechanicName", "Email", "Password1" },
                new object[] { Mechanic.MechanicName, Mechanic.Email, Mechanic.Password1 }, Mechanic.Id);
            LoadMechanics();
            if (Customers.Count == 0) LoadCustomers();
            if (Garages.Count == 0) LoadGarages();
        }

        public void OnPostUpdateGarage()
        {
            UpdateEntry("Garages", new[] { "GarageName", "Email", "Profile", "Password1" },
                new object[] { Garage.GarageName, Garage.Email, Garage.Profile, Garage.Password1 }, Garage.Id);
            LoadGarages();
            if (Customers.Count == 0) LoadCustomers();
            if (Mechanics.Count == 0) LoadMechanics();
        }

        private void UpdateEntry(string tableName, string[] columns, object[] values, int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var setClause = string.Join(",", columns.Select((col, i) => $"{col} = @p{i}"));
                var query = $"UPDATE {tableName} SET {setClause} WHERE Id = @Id";
                using var command = new MySqlCommand(query, conn);
                for (int i = 0; i < values.Length; i++)
                {
                    command.Parameters.AddWithValue($"@p{i}", values[i]);
                }
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        public void OnGetDeleteCustomer(int id)
        {
            DeleteEntry("Customers", id);
            LoadCustomers();
            if (Mechanics.Count == 0) LoadMechanics();
            if (Garages.Count == 0) LoadGarages();
        }

        public void OnGetDeleteMechanic(int id)
        {
            DeleteEntry("Mechanics", id);
            LoadMechanics();
            if (Customers.Count == 0) LoadCustomers();
            if (Garages.Count == 0) LoadGarages();
        }

        public void OnGetDeleteGarage(int id)
        {
            DeleteEntry("Garages", id);
            LoadGarages();
            if (Customers.Count == 0) LoadCustomers();
            if (Mechanics.Count == 0) LoadMechanics();
        }

        private void DeleteEntry(string tableName, int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var query = $"DELETE FROM {tableName} WHERE Id = @Id";
                using var command = new MySqlCommand(query, conn);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }


        public void OnPostCreateCustomer()
        {
            AddEntry("Customers", new[] { "CustomerName", "Email", "Password1" }, new object[]
            {
                Customer.CustomerName,
                Customer.Email,
                Customer.Password1
            });
            LoadCustomers();
            if (Mechanics.Count == 0) LoadMechanics();
            if (Garages.Count == 0) LoadGarages();
        }

        public void OnPostCreateMechanic()
        {
            AddEntry("Mechanics", new[] { "MechanicName", "Email", "Password1" }, new object[]
            {
                Mechanic.MechanicName,
                Mechanic.Email,
                Mechanic.Password1
            });
            LoadMechanics();
            if (Customers.Count == 0) LoadCustomers();
            if (Garages.Count == 0) LoadGarages();
        }

        public void OnPostCreateGarage()
        {
            AddEntry("Garages", new[] { "GarageName", "Email", "Profile", "Password1" }, new object[]
            {
                Garage.GarageName,
                Garage.Email,
                Garage.Profile,
                Garage.Password1
            });
            LoadGarages();
            if (Customers.Count == 0) LoadCustomers();
            if (Mechanics.Count == 0) LoadMechanics();
        }

        private void LoadCustomers()
        {
            Customers = LoadEntries<Customer>("Customers", new[] { "Id", "CustomerName", "Email", "Password1" });
        }

        private void LoadMechanics()
        {
            Mechanics = LoadEntries<Mechanic>("Mechanics", new[] { "Id", "MechanicName", "Email", "Password1" });
        }

        private void LoadGarages()
        {
            Garages = LoadEntries<Garage>("Garages", new[] { "Id", "GarageName", "Email", "Profile", "Password1" });
        }

        private List<T> LoadEntries<T>(string tableName, string[] fields) where T : new()
        {
            var entries = new List<T>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var query = $"SELECT {string.Join(",", fields)} FROM {tableName}";
                using var command = new MySqlCommand(query, conn);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var entry = new T();
                    foreach (var field in fields)
                    {
                        var prop = typeof(T).GetProperty(field);
                        if (prop != null && !reader.IsDBNull(reader.GetOrdinal(field)))
                        {
                            prop.SetValue(entry, reader[field]);
                        }
                    }
                    entries.Add(entry);
                }
                return entries;
            }
        }

        private void AddEntry(string tableName, string[] columns, object[] values)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var columnsString = string.Join(",", columns);
                var placeholders = string.Join(",", new string[values.Length].Select(_ => "?"));
                var query = $"INSERT INTO {tableName} ({columnsString}) VALUES ({placeholders})";
                using var command = new MySqlCommand(query, conn);
                for (int i = 0; i < values.Length; i++)
                {
                    command.Parameters.AddWithValue($"@p{i}", values[i]);
                }
                command.ExecuteNonQuery();
            }
        }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Password1 { get; set; }
    }

    public class Mechanic
    {
        public int Id { get; set; }
        public string MechanicName { get; set; }
        public string Email { get; set; }
        public string Password1 { get; set; }
    }

    public class Garage
    {
        public int Id { get; set; }
        public string GarageName { get; set; }
        public string Email { get; set; }
        public string Profile { get; set; }
        public string Password1 { get; set; }
    }
}
