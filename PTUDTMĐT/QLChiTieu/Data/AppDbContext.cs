using Microsoft.EntityFrameworkCore;
using QLChiTieu.Models;

namespace QLChiTieu.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions => Set<Transaction>();
}
