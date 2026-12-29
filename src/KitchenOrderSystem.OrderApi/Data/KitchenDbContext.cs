using KitchenOrderSystem.Shared.Models; // Dùng lại các Model (MenuItem, Order...) bên project Shared
using Microsoft.EntityFrameworkCore;     // Thư viện Entity Framework Core để làm việc với Database

namespace KitchenOrderSystem.OrderApi.Data;

// Class đại diện cho toàn bộ Database
public class KitchenDbContext : DbContext
{
    // Hàm khởi tạo: nhận thông tin cấu hình đường dẫn file kitchen.db từ Program.cs truyền vào
    public KitchenDbContext(DbContextOptions<KitchenDbContext> options) : base(options)
    {
    }

    // Khai báo 3 bảng sẽ được tạo ra trong Database SQLite
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // Tùy chỉnh cấu trúc bảng và thêm dữ liệu mẫu ban đầu
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Chuyển Enum OrderStatus sang chuỗi ("Pending", "Preparing", "Ready"...) cho dễ đọc trong DB
        modelBuilder.Entity<Order>()
            .Property(o => o.Status)
            .HasConversion<string>();

        // Dữ liệu mẫu: tự động thêm sẵn 5 món ăn khi tạo Database
        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem { Id = 1, Name = "Phở Bò Tái", Price = 45000, Category = "Món chính", IsAvailable = true },
            new MenuItem { Id = 2, Name = "Cơm Gà Xối Mỡ", Price = 40000, Category = "Món chính", IsAvailable = true },
            new MenuItem { Id = 3, Name = "Bún Bò Huế", Price = 50000, Category = "Món chính", IsAvailable = true },
            new MenuItem { Id = 4, Name = "Trà Đào Cam Sả", Price = 25000, Category = "Đồ uống", IsAvailable = true },
            new MenuItem { Id = 5, Name = "Cà Phê Sữa Đá", Price = 20000, Category = "Đồ uống", IsAvailable = true }
        );
    }
}