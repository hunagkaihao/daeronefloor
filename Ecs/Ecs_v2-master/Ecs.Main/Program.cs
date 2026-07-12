using Ecs.Service;
using System.Reflection;
using Shared.Config;
using Ecs.Service.Alloting;
using Ecs.EfCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Ecs.Main.Services;

var builder = WebApplication.CreateBuilder(args);


//*
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder =>
        {
            builder.WithOrigins("http://localhost:8080")
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
        });
});


// Add services to the container.
//注册Ecs的服务
builder.Services.RegisterEcsServices();

//注册EcsDbContext
builder.Services.AddDbContext<EcsDbContext>();

//注册RCS服务
builder.Services.AddSingleton<RcsService>();



//启动后台任务
List<BackGroundJob> bgJobs = Settings.ConfigData.BackgroundJobs;
Assembly assembly = Assembly.Load("Ecs.BgJob");
foreach(BackGroundJob job in bgJobs)
{
    Type extType = typeof(ServiceCollectionHostedServiceExtensions);
    Type? type = assembly.GetType($"Ecs.BgJob.{job.BGJobName}");
    if(type != null)
    {
        MethodInfo? method = extType.GetMethod("AddHostedService", new Type[] { typeof(IServiceCollection) });
        if (method != null)
        {
            method = method.MakeGenericMethod(type);
            method.Invoke(null, new object[] {builder.Services});
        }
    }
}


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string[]? urls = builder.Configuration.GetValue<string>("LaunchUrl")?.Split(",");
builder.WebHost.UseUrls(urls ?? new string[0]);

var app = builder.Build();   
app.Services.StartEcsService();   ///x---

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwagger();
app.UseSwaggerUI();

//app.UseHttpsRedirection();

app.UseCors("AllowAllOrigins");

app.UseAuthorization();

app.MapControllers();

app.Run();