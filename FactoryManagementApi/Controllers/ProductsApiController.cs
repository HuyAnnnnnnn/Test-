using Microsoft.AspNetCore.Mvc;
using FactoryManagementApi.Models;
using FactoryManagementApi.Filters;
using System;
using System.Linq;

namespace FactoryManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsApiController : ControllerBase
    {
        private readonly NorthwindNewContext _context;

        public ProductsApiController(NorthwindNewContext context)
        {
            _context = context;
        }

        // ==========================================
        // MẢNH GHÉP ĐỌC DỮ LIỆU (GET)
        // ==========================================

        // 1. LẤY TOÀN BỘ SẢN PHẨM
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            try
            {
                var products = _context.Products
                    .Select(p => new { p.ProductId, p.ProductName, p.UnitPrice, p.UnitsInStock })
                    .ToList();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL Server: " + ex.Message });
            }
        }

        // 2. LẤY CHI TIẾT SẢN PHẨM THEO ID (Đã thêm ràng buộc :int để tránh xung đột với route /logs)
        [HttpGet("{id:int}")]
        public IActionResult GetProductById(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm có mã ID = {id}" });
            }
            return Ok(new { product.ProductId, product.ProductName, product.UnitPrice, product.UnitsInStock });
        }

        // 3. LẤY LỊCH SỬ GIAO DỊCH GẦN NHẤT (Được ưu tiên xử lý khi gọi /api/productsapi/logs)
        [HttpGet("logs")]
        public IActionResult GetInventoryLogs()
        {
            try
            {
                // Lấy 15 giao dịch xuất/nhập kho mới nhất dưới SQL Server
                var logs = _context.InventoryLogs
                    .OrderByDescending(l => l.Timestamp)
                    .Take(15)
                    .Select(l => new {
                        l.Id,
                        l.ProductId,
                        l.OldStock,
                        l.NewStock,
                        l.Changer,
                        Timestamp = l.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")
                    })
                    .ToList();
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi tải lịch sử nhật ký từ SQL Server: " + ex.Message });
            }
        }

        // ==========================================
        // MẢNH GHÉP GHI DỮ LIỆU & BẢO MẬT (PUT)
        // ==========================================

        // 4. CẬP NHẬT TỒN KHO 
        [HttpPut("update-stock/{id}")]
        [ApiKey] // Kích hoạt màng bảo vệ API Key
        public IActionResult UpdateStock(int id, [FromBody] short newStock)
        {
            // Ràng buộc dữ liệu chống giá trị rác (Data Validation)
            if (newStock < 0)
            {
                return BadRequest(new { message = "Lỗi vận hành: Số lượng hàng tồn kho không được phép âm!" });
            }
            if (newStock > 10000)
            {
                return BadRequest(new { message = "Lỗi vận hành: Vượt quá sức chứa tối đa của kệ kho (10,000)!" });
            }

            try
            {
                var product = _context.Products.Find(id);
                if (product == null)
                {
                    return NotFound(new { message = $"Sản phẩm ID {id} không tồn tại!" });
                }

                short oldStock = product.UnitsInStock ?? 0;
                product.UnitsInStock = newStock; // Áp dụng số lượng mới

                // Tự động ghi nhật ký vận hành (Audit Trail)
                var log = new InventoryLog
                {
                    ProductId = id,
                    OldStock = oldStock,
                    NewStock = newStock,
                    Changer = Request.Headers["X-CHANGER-STATION"].ToString() ?? "Unknown_Station", // Lấy tên trạm gửi
                    Timestamp = DateTime.Now
                };

                _context.InventoryLogs.Add(log);

                // Lưu đồng bộ cả thay đổi tồn kho và dòng nhật ký mới xuống SQL Server
                _context.SaveChanges();

                return Ok(new
                {
                    message = "Cập nhật kho thành công và đã ghi nhật ký!",
                    productId = id,
                    productName = product.ProductName,
                    oldStock = oldStock,
                    newStock = newStock
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi ghi nhận cơ sở dữ liệu: " + ex.Message });
            }
        }
    }
}