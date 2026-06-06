var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Swagger is enabled in all environments for this POC.
app.UseSwagger();
app.UseSwaggerUI();

// No HTTPS redirect: TLS is terminated at the nginx gateway, services talk plain HTTP internally.
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
