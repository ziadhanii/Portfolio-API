using System.Text.Json.Serialization;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDependencies(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Portfolio API",
        Version = "v1",
        Description =
            "This is the API for my portfolio, showcasing my projects and experience in software development.",
        Contact = new OpenApiContact
        {
            Name = "Ziad Hani",
            Email = "ziadhani64@gmail.com",
            Url = new Uri("https://linkedin.com/in/ziadhani")
        }
    });

    c.CustomSchemaIds(type => type.FullName);

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your token in the format: Bearer {your_token}"
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        { new OpenApiSecuritySchemeReference("Bearer", document), new List<string>() }
    });
});

builder.Services.AddHttpClient("GitHub", client => { client.DefaultRequestHeaders.Add("User-Agent", "ASP-Monster"); });

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Portfolio API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// The published live link lands here, so the root shows what the API offers
// and points at the interactive documentation.
app.MapGet("/", () => Results.Content("""
<!doctype html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Portfolio API</title>
</head>
<body style="font-family: system-ui, sans-serif; margin: 3rem auto; max-width: 40rem; line-height: 1.6;">
    <h1>Portfolio API</h1>
    <p>Interactive documentation: <a href="/swagger/index.html">/swagger/index.html</a></p>
    <p>Public endpoints:</p>
    <ul>
        <li><a href="/Profile">/Profile</a></li>
        <li><a href="/Projects">/Projects</a></li>
        <li><a href="/Skills">/Skills</a></li>
        <li><a href="/Stacks">/Stacks</a></li>
        <li><a href="/Technologies">/Technologies</a></li>
        <li><a href="/Certificates">/Certificates</a></li>
        <li><a href="/Analytics/summary">/Analytics/summary</a></li>
    </ul>
</body>
</html>
""", "text/html"));
app.UseExceptionHandler();
app.UseStaticFiles();


using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
try
{
    var context = services.GetRequiredService<ApplicationDbContext>();
    await context.Database.MigrateAsync();

}
catch (Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during migration");
}

// Seeding runs outside the catch above on purpose: a database with no users and no
// configured admin password must stop startup instead of quietly serving without an admin.
var seedingUserManager = services.GetRequiredService<UserManager<ApplicationUser>>();
await ApplicationDbSeeder.SeedAdmin(
    seedingUserManager,
    app.Configuration,
    services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(ApplicationDbSeeder)));

app.Run();