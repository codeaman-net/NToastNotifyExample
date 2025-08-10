using NToastNotify;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;

builder.Services.AddMvc();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers();

services.AddControllersWithViews()
        .AddNToastNotifyToastr(new ToastrOptions
        {
            ProgressBar = true,
            PositionClass = ToastPositions.TopRight,
            NewestOnTop = true,
            PreventDuplicates = true,
            CloseButton = true,
            ShowDuration = 3000
        })
        .AddRazorRuntimeCompilation();

// Add services to the container.
services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseNToastNotify();

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllers();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();