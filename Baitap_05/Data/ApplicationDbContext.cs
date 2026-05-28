using Baitap_05.Models;
using Microsoft.EntityFrameworkCore;

namespace Baitap_05.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Cuoc song" },
            new Category { CategoryId = 2, CategoryName = "Lap trinh" },
            new Category { CategoryId = 3, CategoryName = "Suc khoe" });

        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "Cuoc Song Rat Giong Cuoc Doi",
                Author = "Hai Do",
                Price = 61000,
                Description = "Tap tan van tre trung ve nhung cau chuyen doi thuong, giup doc gia nhin cuoc song nhe nhang va tich cuc hon.",
                Image = "cuoc-song.svg",
                CategoryId = 1
            },
            new Book
            {
                Id = 2,
                Title = "Lap Trinh C# Co Ban",
                Author = "Nguyen Van An",
                Price = 95000,
                Description = "Sach gioi thieu ngon ngu C#, lap trinh huong doi tuong va cac ky thuat xay dung ung dung .NET.",
                Image = "csharp.svg",
                CategoryId = 2
            },
            new Book
            {
                Id = 3,
                Title = "Core Java Fundamentals",
                Author = "Cay Horstmann",
                Price = 130000,
                Description = "Tai lieu nen tang ve Java, cau truc chuong trinh, lop, doi tuong, collection va xu ly ngoai le.",
                Image = "java.svg",
                CategoryId = 2
            },
            new Book
            {
                Id = 4,
                Title = "Song Khoe Moi Ngay",
                Author = "Le Minh",
                Price = 78000,
                Description = "Nhung thoi quen don gian ve dinh duong, van dong va nghi ngoi giup cai thien suc khoe hang ngay.",
                Image = "suc-khoe.svg",
                CategoryId = 3
            });
    }
}
