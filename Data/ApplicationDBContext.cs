using Microsoft.EntityFrameworkCore;
using REPL_solution.Models;

namespace REPL_solution.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
        }
            public DbSet<Category> Categories {  get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Category 1", Description = "Description for Category 1" },
                new Category { Id = 2, Name = "Category 2", Description = "Description for Category 2" },
                new Category { Id = 3, Name = "Category 3", Description = "Description for Category 3" }
            );
        }


    }
}