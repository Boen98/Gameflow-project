using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddValidation();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ITeamStore, EfTeamStore>();
builder.Services.AddScoped<IGameSessieStore, EfGameSessieStore>();
builder.Services.AddScoped<IUserStore, EfUserStore>();
builder.Services.AddScoped<IRestauranttypeStore, EfRestauranttypeStore>();
builder.Services.AddScoped<IVraagStore, EfVraagStore>();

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
app.MapRestauranttypeEndpoints();
app.MapVragenEndpoints();
app.MapPostRondeAfsluitenEndpoint();

await DbSeeder.SeedAsync(app.Services);

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameFlowDb>();
    await RestauranttypeSeeder.SeedAsync(db);
}

app.MapGet(
    "/auth/me",
    async (System.Security.Claims.ClaimsPrincipal gebruiker, UserManager<User> userManager, GameFlowDb db) =>
    {
        // Zoek het team waar deze gebruiker lid van is (null als er geen is)
        var userId = userManager.GetUserId(gebruiker);
        var team = await db.teams.FirstOrDefaultAsync(t => t.Leden.Any(l => l.UserID == userId));

        return Results.Ok(new
        {
            isAdmin = gebruiker.IsInRole("Admin"),
            isSpeler = gebruiker.IsInRole("Speler"),
            teamId = team?.Id
        });
    })
    .RequireAuthorization();

app.Run();
