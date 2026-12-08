using Microsoft.EntityFrameworkCore;
using System;
using lab_web.Models;
using Microsoft.AspNetCore.OutputCaching;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = "Data Source=app.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("ProductsList", policy => policy
        .Expire(TimeSpan.FromSeconds(60))
        .SetVaryByQuery("skip", "limit")
        .Tag("products"));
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

app.Use(async (context, next) =>
{
    await next(context);

    var method = context.Request.Method;
    var status = context.Response.StatusCode;

    if ((HttpMethods.IsPost(method) || HttpMethods.IsPut(method) ||
         HttpMethods.IsDelete(method) || HttpMethods.IsPatch(method)) &&
        status >= 200 && status < 400)
    {
        var cache = context.RequestServices.GetRequiredService<IOutputCacheStore>();
        await cache.EvictByTagAsync("products", context.RequestAborted);
    }
});

app.UseOutputCache();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
