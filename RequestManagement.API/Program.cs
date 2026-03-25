using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RequestManagement.API.Data;
using RequestManagement.API.Middleware;
using RequestManagement.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ─── Controllers ──────────────────────────────────────────────────────────────
// TR: Uygulamada controller'lar var, onları aktif et.
//     Enum'ları JSON'da sayı (1, 2) yerine yazı ("Medium", "Open") olarak göster.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serialize enums as strings in JSON responses (e.g. "High" instead of 2)
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// ─── Custom Validation Error Response ────────────────────────────────────────
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = new Dictionary<string, string[]>();

        foreach (var (key, state) in context.ModelState)
        {
            var messages = state.Errors.Select(e =>
            {
                // Enum deserialization errors come with a long technical message — replace them
                if (e.Exception?.Message.Contains("could not be converted") == true ||
                    e.ErrorMessage.Contains("could not be converted"))
                {
                    // Extract the field name from the JSON path (e.g. "$.priority" → "priority")
                    var field = key.TrimStart('$', '.');
                    field = char.ToUpper(field[0]) + field[1..];

                    var validValues = field switch
                    {
                        "Priority" => "Low, Medium, High",
                        "Status"   => "Open, InProgress, Completed, Cancelled",
                        _          => "valid values"
                    };

                    return $"{field} must be one of the allowed values: {validValues}.";
                }

                return e.ErrorMessage;
            }).ToArray();

            errors[key] = messages;
        }

        return new BadRequestObjectResult(new
        {
            status = 400,
            title  = "One or more validation errors occurred.",
            errors
        });
    };
});

// ─── EF Core + SQLite ─────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ─── Application Services ─────────────────────────────────────────────────────
// EN: Registers RequestService as the concrete implementation of IRequestService.
//     Scoped lifetime means one instance is created per HTTP request.
// TR: RequestService'i IRequestService'in somut implementasyonu olarak kaydeder.
//     Scoped ömrü, her HTTP isteği için bir örnek oluşturulacağı anlamına gelir.
builder.Services.AddScoped<IRequestService, RequestService>();

// ─── Swagger / OpenAPI ────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Request Management API",
        Version     = "v1",
        Description = "RESTful API for request management. Supports creating, listing, updating status and deleting requests.",
        Contact     = new OpenApiContact
        {
            Name = "Request Management Team"
        }
    });

    // Include XML doc comments in Swagger UI
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    // Render enum values as strings in Swagger UI
    options.UseInlineDefinitionsForEnums();
});

// ─── Build ────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ─── Middleware Pipeline ───────────────────────────────────────────────────────
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Request Management API v1");
        options.RoutePrefix = string.Empty; // Serve Swagger UI at root: http://localhost:PORT/
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ─── DB: Schema + Seed (no migration needed, works without dotnet ef CLI) ───────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Creates SQLite file, tables and seeds data if they don't exist
}

app.Run();

// Required by WebApplicationFactory for integration tests
public partial class Program { }
