using UserManagementAPI.Data;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<UserStore>();

if (string.IsNullOrWhiteSpace(builder.Configuration["UserApi:Token"]))
    throw new InvalidOperationException("Configure UserApi__Token before starting the API.");

var app = builder.Build();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<TokenAuthMiddleware>();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.MapControllers();
app.Run();
