using Microsoft.EntityFrameworkCore;

namespace Book.Models
{
    public class BookContext : DbContext  
    {
        public BookContext()
        {

        }
        public BookContext(DbContextOptions<BookContext> options)  
            : base(options)
        {
        }

        public DbSet<User>? Users { get; set; }
        public DbSet<Category>? Categories { get; set; }
        public DbSet<Book>? Books { get; set; }
        public DbSet<Role>? Roles { get; set; }

        public DbSet<BuyBook>? BuyBooks { get; set; }

        public DbSet<Comment>? Comments { get; set; }

        public DbSet<Chapters>? Chapters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.roleID);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.categoryID);

            modelBuilder.Entity<BuyBook>()
                .HasOne(b => b.Book)
                .WithMany(d =>d.buyBooks )
                .HasForeignKey(b => b.bookID);

            modelBuilder.Entity<BuyBook>()
                .HasOne(b => b.User)
                .WithMany(c => c.buyBooks)
                .HasForeignKey(b => b.userID);

            modelBuilder.Entity<Chapters>()
               .HasOne(b => b.Book)
               .WithMany(c => c.chapters)
               .HasForeignKey(b => b.bookID);
        }
    }
}
