using Microsoft.EntityFrameworkCore;
using FactoryManagementApi.Models;

var builder = WebApplication.CreateBuilder(args);


// Đăng ký dịch vụ Controller và Đồ chơi Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<NorthwindNewContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();
app.UseDefaultFiles(); // Tự động tìm file index.html để chạy khi vào trang chủ
app.UseStaticFiles();  // Cho phép Server đọc các file HTML, CSS, JS

// Kích hoạt Swagger khi chạy ở môi trường Dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
//comment
//123

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers(); // Định tuyến tự động theo các API Controller

app.Run();