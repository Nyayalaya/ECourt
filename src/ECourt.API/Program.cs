using ECourt.API.DependencyInjection;
using ECourt.Infrastructure.Persistence.Seeders;

var builder = WebApplication.CreateBuilder(args);

// =======================
// Service registration
// =======================
builder.Services.AddPresentation(builder.Configuration);

var app = builder.Build();

// =======================
// Data Seeder
// =======================

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

// =======================
// HTTP pipeline
// =======================
app.UsePresentation(app.Environment);

app.Run();
