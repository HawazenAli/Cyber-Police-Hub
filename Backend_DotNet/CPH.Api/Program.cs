using Microsoft.EntityFrameworkCore;
using CPH.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// إضافة المتحكمات (Controllers)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ربط قاعدة بيانات SQLite
builder.Services.AddDbContext<CphDbContext>(options =>
    options.UseSqlite("Data Source=cph.db"));

// السماح لـ Angular بالاتصال بالباك إند (CORS)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// تفعيل واجهة Swagger لاختبار الـ API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

app.Run();