using Microsoft.Data.Sqlite;
using Vegan_Cafe_FRIK_v_Tbilisi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Считываем итоговое значение один раз при запуске.
int pageSize = builder.Configuration.GetValue<int>("Catalog:PageSize");
string connectionString = builder.Configuration.GetConnectionString("Cafe")
    ?? throw new InvalidOperationException("Укажи строку подключения ConnectionStrings:Cafe.");

// Ищем файл базы относительно папки приложения и открываем его для чтения.
SQLitePCL.Batteries_V2.Init();
var sqliteSettings = new SqliteConnectionStringBuilder(connectionString);
sqliteSettings.DataSource = Path.GetFullPath(sqliteSettings.DataSource, builder.Environment.ContentRootPath);
sqliteSettings.Mode = SqliteOpenMode.ReadOnly;

builder.Services.AddSingleton(new CatalogSettings
{
    PageSize = pageSize,
    ConnectionString = sqliteSettings.ToString(),
    DatabaseName = Path.GetFileName(sqliteSettings.DataSource)
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
