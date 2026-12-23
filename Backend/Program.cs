using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddValidation();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ITeamStore, EfTeamStore>();
builder.Services.AddScoped<IGameSessieStore, EfGameSessieStore>();
builder.Services.AddScoped<IUserStore, EfUserStore>();
<<<<<<< HEAD
builder.Services.AddScoped<IRestauranttypeStore, EfRestauranttypeStore>();
=======
builder.Services.AddScoped<IVraagStore, EfVraagStore>();
>>>>>>> origin/Developer

var connectionString =
    builder.Configuration.GetConnectionString("Database");

builder.Services.AddSqlServer<GameFlowDb>(connectionString);

builder.Services.AddAuthentication();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(
        "canManageGameSessions",
        policy => policy.RequireRole("Editor", "Admin"))
    .AddPolicy(
        "IsPlayer",
        policy => policy.RequireRole("Speler"));

builder.Services.AddIdentityApiEndpoints<User>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<GameFlowDb>();

builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowCredentials()
            .AllowAnyHeader()
            .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("/auth").MapIdentityApi<User>();

app.MapMaakSpelerEndpoint();
app.MapTeamEndpoints();
app.MapGameSessiesEndpoints();
app.MapUserEndpoints();
<<<<<<< HEAD
app.MapRestauranttypeEndpoints();
=======
app.MapVragenEndpoints();
>>>>>>> origin/Developer

await DbSeeder.SeedAsync(app.Services);

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameFlowDb>();
    await RestauranttypeSeeder.SeedAsync(db);
}

app.MapGet(
    "/auth/me",
    (System.Security.Claims.ClaimsPrincipal gebruiker) =>
        Results.Ok(new
        {
            isAdmin = gebruiker.IsInRole("Admin"),
            isSpeler = gebruiker.IsInRole("Speler")
        }))
    .RequireAuthorization();

app.Run();