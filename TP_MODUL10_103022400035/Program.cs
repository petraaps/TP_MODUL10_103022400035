var builder = WebApplication.CreateBuilder(args);

// 1. DAFTARKAN SERVICES
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. AKTIFKAN SWAGGER (Taruh di luar IF IsDevelopment dulu untuk memastikan)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Movie API V1");
    c.RoutePrefix = "swagger"; // Ini memastikan rutenya adalah /swagger
});

app.UseHttpsRedirection();
app.UseAuthorization();

// 3. MAP CONTROLLER (WAJIB ADA)
app.MapControllers();

app.Run();