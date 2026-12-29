using KitchenOrderSystem.OrderApi.Data; // Gọi cơ sở dữ liệu KitchenDbContext
using KitchenOrderSystem.Shared.Models; // Gọi mẫu dữ liệu MenuItem
using Microsoft.AspNetCore.Mvc;         // Thư viện tạo Web API Controller
using Microsoft.EntityFrameworkCore;    // Thư viện truy vấn SQLite bất đồng bộ (ToListAsync)

namespace KitchenOrderSystem.OrderApi.Controllers;

[ApiController]
[Route("api/menu")] // Đường dẫn truy cập: /api/menu
public class MenuController : ControllerBase
{
    private readonly KitchenDbContext _context;

    // Nhận KitchenDbContext từ hệ thống để thao tác với bảng MenuItems
    public MenuController(KitchenDbContext context)
    {
        _context = context;
    }

    // API lấy toàn bộ danh sách món ăn đang còn bán (GET /api/menu)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuItem>>> GetMenu()
    {
        var items = await _context.MenuItems
            .Where(m => m.IsAvailable) // Chỉ lấy các món còn bán
            .ToListAsync();

        return Ok(items); // Trả về mã 200 kèm danh sách món dạng JSON
    }
}