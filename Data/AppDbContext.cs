using Microsoft.EntityFrameworkCore;
using FinancesApi.Models;


namespace FinancesApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Aquí defines tus tablas. "Users" es el nombre en C#, "users" (o similar) en Postgres.
    public DbSet<User> Users => Set<User>();
}