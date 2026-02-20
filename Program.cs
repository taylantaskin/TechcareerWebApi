using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechcareerWebApi.Data;
using TechcareerWebApi.Entities;
using System.Text.Json.Serialization; // Bu satırı en üste ekle

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Identity Ayarları
builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// --- GÜNCELLENEN KISIM BURASI ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Sonsuz döngüyü (Object Cycle) engellemek için bu ayarı ekliyoruz
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
// -------------------------------

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 3. Kimlik Doğrulama Sıralaması
app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllers();

// 4. SEED DATA: Admin ve Rolleri Hazırlayan Kısım
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    var userManager = services.GetRequiredService<UserManager<User>>();

    // Rolleri oluştur
    string[] roles = { "Admin", "User" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }
    }

    // Admin kullanıcısını ekle
    var adminEmail = "admin@techcareer.net";
    var existingUser = await userManager.FindByEmailAsync(adminEmail);

    if (existingUser == null)
    {
        var user = new User
        {
            UserName = adminEmail,
            Email = adminEmail,
            Name = "Admin Tech",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, "Admin123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }
    }
}

app.Run();