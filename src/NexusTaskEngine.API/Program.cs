using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using NexusTaskEngine.Application;
using NexusTaskEngine.Infrastructure;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Adiciona os serviços de infraestrutura (DbContext, PostgreSQL)
builder.Services.AddInfrastructure(builder.Configuration);

// Adiciona os serviços de aplicação (Services, Validators)
builder.Services.AddApplication();

// Configura os controllers e validação automática com FluentValidation
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// Configura o Swagger com documentação XML
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Nexus Task Engine - API Loja de Semijoias",
        Version = "v1",
        Description = "API REST de alta performance para gerenciamento de uma loja de semijoias. " +
                      "Oferece operações CRUD para categorias, produtos, clientes e pedidos, " +
                      "com persistência em PostgreSQL, validação FluentValidation e documentação Swagger.",
        Contact = new OpenApiContact
        {
            Name = "Nexus Task Engine",
            Url = new Uri("https://github.com/nexus-task-engine")
        }
    });

    // Inclui comentários XML dos controllers e DTOs na documentação
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Aplica migrações pendentes automaticamente (útil quando sobe via Docker)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NexusTaskEngine.Infrastructure.Data.LojaDbContext>();
    db.Database.Migrate();
}

// Configura o pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Nexus Task Engine API v1");
    });
}

app.UseAuthorization();
app.MapControllers();

app.Run();
