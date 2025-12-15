using Microsoft.EntityFrameworkCore;   // ✅ 이거 꼭 추가해야 함
using MyTest.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); // ✅ Controller 기반이면 반드시 필요
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<MovieDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

var app = builder.Build();

app.MapGet("/", () => "OK");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.MapControllers(); // ✅ Controller 자동 매핑

app.Run();







