using KitchenOrderSystem.OrderApi.Data; // Gọi cơ sở dữ liệu KitchenDbContext
using KitchenOrderSystem.Shared.DTOs;   // Gọi dữ liệu đầu vào CreateOrderRequest
using KitchenOrderSystem.Shared.Models; // Gọi mẫu dữ liệu Order, OrderItem, OrderStatus
using Microsoft.AspNetCore.Mvc;         // Thư viện tạo Web API Controller
using Microsoft.EntityFrameworkCore;    // Thư viện truy vấn SQLite (Include, FirstOrDefaultAsync)

namespace KitchenOrderSystem.OrderApi.Controllers;

[ApiController]
[Route("api/orders")] // Đường dẫn truy cập: /api/orders
public class OrdersController : ControllerBase
{
    private readonly KitchenDbContext _context;

    public OrdersController(KitchenDbContext context)
    {
        _context = context;
    }

    // 1. API lấy danh sách tất cả đơn hàng, đơn mới nhất xếp lên đầu (GET /api/orders)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        var orders = await _context.Orders
            .Include(o => o.Items)               // Lấy kèm danh sách từng món trong đơn
            .OrderByDescending(o => o.CreatedAt) // Sắp xếp đơn mới nhất lên trước
            .ToListAsync();

        return Ok(orders);
    }

    // 2. API xem chi tiết 1 đơn hàng theo mã Id (GET /api/orders/1)
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetOrderById(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return NotFound(new { message = "Không tìm thấy đơn hàng này." }); // Trả lỗi 404 nếu không có

        return Ok(order);
    }

    // 3. API tạo đơn đặt món mới (POST /api/orders)
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        // Kiểm tra khách có chọn món nào chưa
        if (request.Items == null || request.Items.Count == 0)
            return BadRequest(new { message = "Vui lòng chọn ít nhất 1 món ăn." });

        // Tạo khung đơn hàng mới
        var order = new Order
        {
            OrderCode = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}", // Sinh mã đơn ngẫu nhiên
            CustomerName = request.CustomerName,
            TableNumber = request.TableNumber,
            Status = OrderStatus.Pending, // Trạng thái ban đầu là chờ bếp nhận
            CreatedAt = DateTime.UtcNow
        };

        decimal totalAmount = 0;

        // Duyệt qua từng món khách gửi lên để lấy đúng tên và giá từ Database (tránh bị gian lận giá)
        foreach (var itemReq in request.Items)
        {
            var menuItem = await _context.MenuItems.FindAsync(itemReq.MenuItemId);
            if (menuItem == null || !menuItem.IsAvailable)
                return BadRequest(new { message = $"Món có mã {itemReq.MenuItemId} không tồn tại hoặc đã hết." });

            if (itemReq.Quantity <= 0)
                return BadRequest(new { message = "Số lượng món phải lớn hơn 0." });

            order.Items.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                MenuItemName = menuItem.Name,
                Quantity = itemReq.Quantity,
                UnitPrice = menuItem.Price
            });

            totalAmount += menuItem.Price * itemReq.Quantity; // Cộng dồn tổng tiền
        }

        order.TotalAmount = totalAmount;

        // Lưu đơn hàng vào file database kitchen.db
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Trả về mã 201 (Tạo thành công) kèm dữ liệu đơn vừa tạo
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }
}