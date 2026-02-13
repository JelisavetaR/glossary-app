using Microsoft.EntityFrameworkCore;
using GlossaryAPI.Models;

namespace GlossaryAPI.Data
{
    public class GlossaryDbContext : DbContext
    {
        public GlossaryDbContext(DbContextOptions<GlossaryDbContext> options) : base(options) { }
        public DbSet<GlossaryTerm> GlossaryTerms { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //seed
            modelBuilder.Entity<GlossaryTerm>().HasData(
                new GlossaryTerm { Id = 1, Term = "abyssal plain", Definition = "The ocean floor offshore from the continental margin, usually very flat with a slight slope.", Status = TermStatus.Published, Author = "admin" },
                new GlossaryTerm { Id = 2, Term = "accrete", Definition = "v. To add terranes (small land masses or pieces of crust) to another, usually larger, land mass.", Status = TermStatus.Draft, Author = "admin" }
            );

            modelBuilder.Entity<User>().HasData(
                 new User { Id = 1, Username = "admin", Password = "admin" }
            );
        }

    }
}

