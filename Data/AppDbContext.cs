using TodoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace TodoApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }
        
        public DbSet<TodoItem> Todos { get; set; }
    }
}
