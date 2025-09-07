using Microsoft.EntityFrameworkCore;
using WebApplicationDotnet.models;
namespace WebApplicationDotnet.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}