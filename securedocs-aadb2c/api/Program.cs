
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=securedocs.db"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(); // Configure with AAD B2C in appsettings
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
var app = builder.Build(); app.UseSwagger(); app.UseSwaggerUI();
app.UseAuthentication(); app.UseAuthorization();

app.MapGet("/api/docs", async (AppDb db) => await db.Docs.AsNoTracking().ToListAsync()).RequireAuthorization();
app.MapPost("/api/docs", async (AppDb db, Doc d) => { db.Docs.Add(d); await db.SaveChangesAsync(); return Results.Created($"/api/docs/{d.Id}", d); }).RequireAuthorization();
app.Run();

public class AppDb : DbContext { public AppDb(DbContextOptions<AppDb> o):base(o){} public DbSet<Doc> Docs => Set<Doc>(); }
public class Doc { public int Id {get;set;} public string Name {get;set;} = ""; public string Owner {get;set;} = ""; public DateTime CreatedUtc {get;set;} = DateTime.UtcNow; }
