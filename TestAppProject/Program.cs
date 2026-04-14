var builder = WebApplication.CreateBuilder(args);

builder.Configuration["ApiKey"] = "my-secret-key";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS for frontend development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

builder.Services.AddSingleton<TestAppProject.Repositories.IProductRepository, TestAppProject.Repositories.InMemoryProductRepository>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = TestAppProject.Security.ApiKeyAuthenticationHandler.SchemeName;
    options.DefaultChallengeScheme = TestAppProject.Security.ApiKeyAuthenticationHandler.SchemeName;
})
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, TestAppProject.Security.ApiKeyAuthenticationHandler>(TestAppProject.Security.ApiKeyAuthenticationHandler.SchemeName, _ => { });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseCors();

app.MapControllers();

app.Run();

public partial class Program { }
