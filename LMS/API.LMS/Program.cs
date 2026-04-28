using API.LMS.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(opts =>
{
    // ignore cycles so Course -> Assignments -> ModuleAssignment -> Assignment doesn't blow up
    opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    opts.JsonSerializerOptions.WriteIndented = true;
});

// DataStore is a singleton so all controllers share the same in-memory data
builder.Services.AddSingleton<DataStore>();

var app = builder.Build();

// Make sure the DataStore is created on startup so it loads from disk
app.Services.GetRequiredService<DataStore>();

app.UseRouting();
app.MapControllers();

// Default port 5050 so it doesn't conflict with anything else
app.Run("http://localhost:5050");
