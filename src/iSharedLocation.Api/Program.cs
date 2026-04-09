using iSharedLocation.Api.Endpoints;
using iSharedLocation.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SessionService>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.MapSessionEndpoints();

app.Run();

public partial class Program { }
