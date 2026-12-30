using Microsoft.EntityFrameworkCore;
using portalPlanilhaSwapApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tickets.db"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

//A condicional abaixo vai criar o banco de dados e as tabelas automaticamente caso elas não existam, se existir nada acontecerá
using(var escopo = app.Services.CreateScope())
{
    var bancoDeDados = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
    bancoDeDados.Database.EnsureCreated();
}

app.UseCors("PermitirFrontend");
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();
