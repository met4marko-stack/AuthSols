using AuthModule;
using AuthModule.Data;
using AuthModule.Extensions;
using AuthModule.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Auth API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT Authorization header using the Bearer scheme."
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });

    var baseDirectory = AppContext.BaseDirectory;
    var files = Directory.EnumerateFiles(baseDirectory, "*.xml", SearchOption.TopDirectoryOnly);
    foreach (var file in files)
    {
        c.IncludeXmlComments(file);
    }
});


//builder.Services.AddAuthModuleSetup(builder.Configuration);
builder.Services.AddAuthModule((IConfiguration)builder.Configuration);

builder.Services.AddDbContext<AuthDbContext>((serviceProvider, options) =>
{
    // Obtenemos el Accessor que el Middleware llenará en cada petición
    var tenantAccessor = serviceProvider.GetRequiredService<ITenantConnectionAccessor>();
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();

    // Recuperamos la plantilla de conexión del appsettings.json (Nombre corregido)
    string template = configuration.GetConnectionString("SqlServerConnection")
        ?? throw new InvalidOperationException("No se encontró la cadena 'SqlServerConnection' en appsettings.");

    if (tenantAccessor.HasTenant)
    {
        // REEMPLAZO DINÁMICO: Cambiamos {DatabaseName} por el nombre real recuperado de TrazoTenantDB
        string connectionString = template.Replace("{DatabaseName}", tenantAccessor.DataBaseName);
        options.UseSqlServer(connectionString);
    }
    else
    {
        options.UseSqlServer(template.Replace("{DatabaseName}", "AuthDefaultDB"));
    }
    });

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthTenantModule();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

        var authContext = services.GetRequiredService<AuthDbContext>();
        await authContext.Database.MigrateAsync();

        var seedService = services.GetRequiredService<SeedDataService>();
        await seedService.SeedAsync();
}


app.Run();