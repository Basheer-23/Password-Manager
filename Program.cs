using Microsoft.EntityFrameworkCore;
using SecurePass_AI.Data;
using SecurePass_AI.Services;

var builder = WebApplication.CreateBuilder(args);

// 🔹 ربط SQL Server DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 تسجيل الـ PasswordService للاعتماد (Dependency Injection)
builder.Services.AddScoped<PasswordService>();

// 🔹 إضافة MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 🔹 إعدادات الـ HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// 🔹 خريطة الـ Controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Welcome}/{id?}");

app.Run();