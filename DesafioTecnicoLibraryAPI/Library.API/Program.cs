using Livraria.API.Infrastructure;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

// Cria a instância do builder para configurar a aplicação
var builder = WebApplication.CreateBuilder(args);

// Ativa as contreollers da API
builder.Services.AddControllers();

// Ativa o CORS para permitir que a aplicação Angular acesse a API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularCORS", policy =>
    {
        policy.WithOrigins("http://localhost:4200")  // ← Angular!
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Ativa o sistema de versionamento da API
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = Microsoft.AspNetCore.Mvc.Versioning.ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader("api-version"));
});

// Adiciona versões da API para documentação
builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.SubstituteApiVersionInUrl = true;
});

// Criando o Swagger para gerar documentação da API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Library API",
        Version = "v1",
        Description = "API para gerenciamento de livros, autores e gêneros"
    });
});

// Configurando o banco Sql Server
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Ativa o Swagger apenas em ambiente de desencvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Library API v1");
    });
}

app.UseCors("AngularCORS");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
