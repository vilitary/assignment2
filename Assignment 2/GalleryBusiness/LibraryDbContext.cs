using GalleryBusiness.Models;
using Microsoft.EntityFrameworkCore;

namespace GalleryBusiness;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();
    public DbSet<Session> Sessions => Set<Session>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.ID);
            entity.Property(x => x.FullName).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Password).IsRequired().HasMaxLength(255);
            entity.Property(x => x.Role).IsRequired().HasMaxLength(20);
            entity.HasIndex(x => x.Email).IsUnique();

            entity.HasCheckConstraint("CK_User_Role", "[Role] IN ('Admin', 'Student')");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(x => x.ID);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Author).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Category).HasMaxLength(100);
            entity.Property(x => x.ISBN).HasMaxLength(20);
            entity.HasIndex(x => x.ISBN).IsUnique();

            entity.HasCheckConstraint("CK_Book_Quantity", "[Quantity] >= 0");
        });

        modelBuilder.Entity<BorrowRecord>(entity =>
        {
            entity.HasKey(x => x.ID);

            entity.HasOne(x => x.User)
                .WithMany(u => u.BorrowRecords)
                .HasForeignKey(x => x.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Book)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(x => x.BookID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(x => x.SessionID);

            entity.HasOne(x => x.User)
                .WithMany(u => u.Sessions)
                .HasForeignKey(x => x.UserID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed admin + student
        modelBuilder.Entity<User>().HasData(
            new User
            {
                ID = 1,
                FullName = "System Admin",
                Email = "admin@fpt.edu.vn",
                Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                Role = "Admin",
                CreatedAt = DateTime.Now
            },
            new User
            {
                ID = 2,
                FullName = "Student One",
                Email = "student@fpt.edu.vn",
                Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                Role = "Student",
                CreatedAt = DateTime.Now
            }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                ID = 1,
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Category = "Programming",
                ISBN = "ISBN001",
                Quantity = 5,
                CreatedAt = DateTime.Now
            },
            new Book
            {
                ID = 2,
                Title = "ASP.NET Core in Action",
                Author = "Andrew Lock",
                Category = "Web Development",
                ISBN = "ISBN002",
                Quantity = 3,
                CreatedAt = DateTime.Now
            }
        );
    }
}