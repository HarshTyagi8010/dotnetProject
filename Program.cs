using Microsoft.EntityFrameworkCore;
using DotNetStarterApi.Data;
                                    
var builder = WebApplication.CreateBuilder(args);    
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("StarterDb"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Enable CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ✅ Use Swagger always
app.UseSwagger();
app.UseSwaggerUI();

// ✅ Use CORS before routes
app.UseCors("AllowAll");

// Optional: comment HTTPS redirection if needed
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
app.Run();
