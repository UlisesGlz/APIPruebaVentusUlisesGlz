using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using PruebaVentusUlisesGlz.Application.Configuration;
using PruebaVentusUlisesGlz.Application.Interfaces;
using PruebaVentusUlisesGlz.Application.Services;
using PruebaVentusUlisesGlz.Infrastructure.Authentication;
using PruebaVentusUlisesGlz.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);
var connectionString = EnvironmentSettingsLoader.LoadConnectionString();
builder.Services.AddDbContext<TaskDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITaskAuditService, TaskAuditService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<IUserAuthService, UserAuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISessionTokenValidator, SessionTokenValidator>();
builder.Services.AddScoped<IUserInitializer, UserInitializer>();
builder.Services.AddJwtAuthentication();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "PruebaTecnicaUlisesGlz", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token. Example: Bearer {your_token}"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var userInitializer = scope.ServiceProvider.GetRequiredService<IUserInitializer>();
    await userInitializer.InitializeAsync();
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAngular");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
