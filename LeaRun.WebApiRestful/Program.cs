using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore;
using static System.Net.WebRequestMethods;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//builder.WebHost.UseUrls("http://localhost:5001");
builder.WebHost.UseUrls("http://192.168.10.11:5001");
//添加cors 服务 配置跨域处理
//配置跨域处理
builder.Services.AddCors(options =>
{
    options.AddPolicy("any", builder =>
    {
        builder.SetIsOriginAllowed(_ => true)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();//指定处理cookie
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();
//配置跨域Cors
app.UseCors("any");
app.UseHttpsRedirection();

app.UseAuthorization();


app.MapControllers();

app.Run();
