using KitchenOrderSystem.OrderApi.Data; // Gọi thư mục chứa KitchenDbContext
using Microsoft.EntityFrameworkCore;     // Gọi thư viện làm việc với cơ sở dữ liệu (EF Core)

var builder = WebApplication.CreateBuilder(args);

// --- Khu vực đăng ký các dịch vụ cho hệ thống ---

builder.Services.AddControllers(); // Bật tính năng Controller (API nhận/trả dữ liệu)
builder.Services.AddOpenApi();     // Bật tài liệu mô tả API (OpenAPI)

// Đăng ký KitchenDbContext dùng SQLite và đọc đường dẫn file kitchen.db từ appsettings.json
builder.Services.AddDbContext<KitchenDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build(); // Khởi tạo ứng dụng web API

// --- Khu vực cấu hình cách ứng dụng xử lý yêu cầu từ người dùng ---

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Chỉ bật tài liệu API khi đang ở chế độ lập trình (Development)
}

app.UseHttpsRedirection(); // Tự động chuyển sang kết nối bảo mật HTTPS
app.UseAuthorization();    // Bật kiểm tra quyền truy cập
app.MapControllers();      // Kết nối các đường dẫn URL vào đúng Controller

app.Run(); // Chạy ứng dụng