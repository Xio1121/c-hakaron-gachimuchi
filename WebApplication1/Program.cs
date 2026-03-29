var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddControllersWithViews(); // коробка с инструментами, из которой собираем приложение 

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseCors(cors => cors.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
}

app.UseRouting();
app.MapControllers();
app.Run();