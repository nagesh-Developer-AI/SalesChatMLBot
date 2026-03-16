using SalesAIChatbot.Data;
using SalesAIChatbot.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ExcelService>();

builder.Services.AddScoped<ChatService>();

var app = builder.Build();


app.UseDefaultFiles();
app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    var excel = scope.ServiceProvider.GetRequiredService<ExcelService>();

    string path = "Dataset/AI-sample-data.xlsx";

    if (File.Exists(path))
        excel.ImportExcel(path);
}

MLTrainer.Train();

app.MapControllers();

app.Run();