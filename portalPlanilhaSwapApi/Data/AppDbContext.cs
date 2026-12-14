using Microsoft.EntityFrameworkCore;
using portalPlanilhaSwapApi.Models;

namespace portalPlanilhaSwapApi.Data;

public class AppDbContext:DbContext
{
    //perguntar depois o que seria o DbContextOptions e o que esse <AppDbContext> faz
    //perguntar como funciona essa palavra chave "base" e como funciona esse options
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options){}

    //perguntar como funciona o DbSet e como funciona a arrow function
    //perguntar o que o Set faz
    public DbSet<TicketRegistro> TicketRegistros => Set<TicketRegistro>();
}