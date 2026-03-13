using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WildWays.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<WildWaysContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WildWaysContext") ?? throw new InvalidOperationException("Connection string 'WildWaysContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dieren}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
