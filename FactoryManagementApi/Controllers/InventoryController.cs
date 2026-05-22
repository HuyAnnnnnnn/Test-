using Microsoft.AspNetCore.Mvc;
using FactoryManagementApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace FactoryManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        // Khởi tạo danh sách vật tư dạng Đối tượng (Lưu tạm trên RAM)
        private static readonly List<Material> Materials = new List<Material>
        {
            new Material { Id = 101, Name = "Chip M1", Stock = 50, Status = "OK" },
            new Material { Id = 102, Name = "Màn hình LCD", Stock = 12, Status = "NG" },
            new Material { Id = 103, Name = "Vỏ nhôm vỏ máy", Stock = 100, Status = "OK" }
        };

        // 1. LẤY TOÀN BỘ VẬT TƯ (GET: api/inventory)
        [HttpGet]
        public IActionResult GetAll() => Ok(Materials);

        // 2. LẤY 1 VẬT TƯ THEO ID (GET: api/inventory/101)
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = Materials.FirstOrDefault(m => m.Id == id);
            if (item == null) return NotFound(new { message = "Không thấy vật tư!" }); // Trả về 404

            return Ok(item); // Trả về 200 kèm đối tượng vật tư
        }

        // 3. THÊM VẬT TƯ MỚI (POST: api/inventory)
        [HttpPost]
        public IActionResult Create([FromBody] Material newMaterial)
        {
            // Tự động tăng ID tiếp theo
            newMaterial.Id = Materials.Max(m => m.Id) + 1;
            Materials.Add(newMaterial);

            return StatusCode(201, new { message = "Đã thêm mới!", data = newMaterial }); // Trả về 21Created
        }

        // 4. CẬP NHẬT VẬT TƯ (PUT: api/inventory/101)
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Material updatedMaterial)
        {
            var item = Materials.FirstOrDefault(m => m.Id == id);
            if (item == null) return NotFound(new { message = "Không tìm thấy vật tư để sửa!" });

            // Cập nhật thông tin mới từ máy quét gửi lên
            item.Name = updatedMaterial.Name;
            item.Stock = updatedMaterial.Stock;
            item.Status = updatedMaterial.Status;

            return Ok(new { message = "Cập nhật thành công!", data = item });
        }

        // 5. XÓA VẬT TƯ (DELETE: api/inventory/101)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = Materials.FirstOrDefault(m => m.Id == id);
            if (item == null) return NotFound(new { message = "Không tìm thấy để xóa!" });

            Materials.Remove(item);
            return Ok(new { message = $"Đã xóa vật tư mã {id} ra khỏi hệ thống ca làm việc" });
        }
    }
}