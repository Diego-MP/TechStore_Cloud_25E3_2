using Microsoft.EntityFrameworkCore;
using Tech.Store.Cloud.Api.Models;

namespace Tech.Store.Cloud.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ProdutoModel> Produtos { get; set; }
}