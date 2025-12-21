using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Services.Auth;
using DiplomMagistrProject.Application.Services.CPU;
using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.Services.Motherboard;
using DiplomMagistrProject.Application.Services.PersonalComputer;
using DiplomMagistrProject.Application.Services.RAM;
using DiplomMagistrProject.Application.Services.RAM.RAMType;
using DiplomMagistrProject.Application.Services.VideoCard;
using DiplomMagistrProject.Application.Services.VideoCard.GPU;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = new Microsoft.AspNetCore.Http.PathString("/Auth/Login");
        options.AccessDeniedPath = new Microsoft.AspNetCore.Http.PathString("/Auth/Login");
    });
builder.Services.AddControllersWithViews();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddDbContext<UpgradePCApplicationContext>(options =>
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnectionString"));
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<ICPUService, CPUService>();
builder.Services.AddScoped<IRAMTypeService, RAMTypeService>();
builder.Services.AddScoped<IDriveService, DriveService>();
builder.Services.AddScoped<IGPUService, GPUService>();
builder.Services.AddScoped<IMotherboardService, MotherboardService>();
builder.Services.AddScoped<IRAMService, RAMService>();
builder.Services.AddScoped<IVideoCardService, VideoCardService>();
builder.Services.AddScoped<IPCBuildService, PCBuildService>();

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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        options.RoutePrefix = "swagger";
    });
}

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PCBuild}/{action=Index}/{id?}");

app.Run();
