using Interfaces;
using Repositorio;
using Services;

var builder = WebApplication.CreateBuilder(args);


//Habilitar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAndroid", policy => {
        policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});


//Llamado a la cadena de conexión
builder.Services.AddScoped<ICategoria>(provider =>
{
    var conexion = builder.Configuration.GetConnectionString("ConexionBD");
    return new CategoriaRepository(conexion);
});

builder.Services.AddScoped<ServicesCategoria>();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("PermitirAndroid");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
