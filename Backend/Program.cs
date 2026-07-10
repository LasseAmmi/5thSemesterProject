using Backend.DAL;

var builder = WebApplication.CreateBuilder(args);

var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Port=5432;Database=grape_db;Username=postgres;Password=postgres";

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddScoped<IGrapeDAO>(_ => new GrapeDAO(connectionString));
builder.Services.AddScoped<IHarvestDAO>(_ => new HarvestDAO(connectionString));
builder.Services.AddScoped<IJuiceDAO>(_ => new JuiceDAO(connectionString));
builder.Services.AddScoped<IWineDAO>(_ => new WineDAO(connectionString));
builder.Services.AddScoped<IWineJuiceDAO>(_ => new WineJuiceDAO(connectionString));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Backend API v1");
    options.RoutePrefix = "swagger";
});

app.UseAuthorization();
app.MapControllers();

app.Run();
