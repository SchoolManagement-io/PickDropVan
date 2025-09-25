using Microsoft.EntityFrameworkCore;
using PickDropVan.Data;
using PickDropVan.Services;
using PickDropVan.Hubs;
using PickDropVan.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Add SignalR for real-time communication
builder.Services.AddSignalR();

// Add DbContext with MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

// Add session services
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register background services
builder.Services.AddHostedService<NotificationCleanupService>();

// Add API controllers
builder.Services.AddControllers();

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Add session middleware
app.UseSession();

app.UseAuthorization();

// Configure endpoints
app.MapRazorPages();
app.MapControllers();

// Map SignalR hubs
app.MapHub<ServiceTrackingHub>("/serviceTrackingHub");
app.MapHub<PickDropVan.SignalR.ChatHub>("/chatHub");

app.Run();
