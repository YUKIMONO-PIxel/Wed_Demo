using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PhoneStoreApi.Data;
using PhoneStoreApi.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------
// 1️⃣  Cấu hình DbContext (SQL Server)
// -------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// -------------------------------------------------
// 2️⃣  Đăng ký Services (DI)
// -------------------------------------------------
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// -------------------------------------------------
// 3️⃣  CORS – cho phép mọi origin (đơn giản cho demo)
// -------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("OpenCors", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// -------------------------------------------------
// 4️⃣  Authentication – JWT
// -------------------------------------------------
var jwtSection = builder.Configuration.GetSection("Jwt");

// ----- Bảo vệ secret key không được null -----
var secret = jwtSection["SecretKey"];
if (string.IsNullOrWhiteSpace(secret))
    throw new InvalidOperationException("Jwt:SecretKey is missing in configuration.");

var key = Encoding.UTF8.GetBytes(secret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;   // dev only
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// -------------------------------------------------
// 5️⃣  Controllers + Swagger
// -------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// -------------------------------------------------
var app = builder.Build();

// -------------------------------------------------
// 6️⃣  Seed data (admin + products)
// -------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(db);
}

// -------------------------------------------------
// 7️⃣  Middleware pipeline
// -------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

/* ==== NEW: phục vụ front‑end tĩnh ==== */
app.UseDefaultFiles();   // Tìm index.html trong wwwroot khi truy cập "/"
app.UseStaticFiles();    // Phục vụ css, js, img, … trong wwwroot

// Nếu bạn muốn mọi route chưa khớp trả về index.html (SPA), bỏ comment dòng dưới đây:
// app.MapFallbackToFile("index.html");

/* ==== Khi không có wwwroot và muốn root → Swagger, hãy bỏ comment ==== */
// app.MapGet("/", () => Results.Redirect("/swagger"));
/* ================================================= */

app.UseHttpsRedirection();      // redirect HTTP → HTTPS (có thể comment nếu chỉ dùng HTTP)
app.UseCors("OpenCors");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
