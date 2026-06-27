using Microsoft.EntityFrameworkCore; //EF core ---> DbContext, DbContextOptions, DbSet
using TaskFlow.Api.Entities; //TodoItem entity 

namespace TaskFlow.Api.Data
{
    public class AppDbContext: DbContext
    {
      public AppDbContext(DbContextOptions<AppDbContext> options ) : base(options)
        {
        }
      
      public DbSet <TodoItem> Todos { get; set; }


    }
}
