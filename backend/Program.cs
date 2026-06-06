using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using backend;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    string conn = "Server=localhost;Port=3306;Database=urlshort;Uid=root;Pwd=admin123;";
    opt.UseMySql(conn , ServerVersion.AutoDetect(conn));
});

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("policy" , policy =>
    {
        policy.WithOrigins(
            "http://localhost:5500",
            "http://127.0.0.1:5500"
        ).AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});
var app = builder.Build();


app.UseCors("policy");

app.MapGet("/ping" , () => Results.Ok(new {data = "PONG"}));

app.MapPost("/api/shorten" , async (AppDbContext ctx , JsonElement request) =>
{
    var code = request.TryGetProperty("shortcode" , out _);

    string urlCode = !code ? $"{Guid.NewGuid().ToString("N").Substring(0 , 6)}" : request.GetProperty("shortcode").GetString();
    string longUrl= request.GetProperty("url").GetString();

    var data = new urls
    {
        shortcode = urlCode,
        url = longUrl,
        created_at = DateTime.Now,
        updated_at = DateTime.Now
    };

    var res = await ctx.urls.AddAsync(data);

    await ctx.SaveChangesAsync();

    return Results.Created(string.Empty,data);
});

app.MapGet("/api/shorten/{code}" , async ([FromRoute]string code, AppDbContext ctx)=>
{
    var url = await ctx.urls.FirstOrDefaultAsync(e => e.shortcode == code);
    if (url is null)return Results.NotFound();
    return Results.Ok(url);
});
app.MapGet("/api/shorten/" , async (AppDbContext ctx)=>
{
    var url = await ctx.urls.ToListAsync(); 
    if (url is null)return Results.NotFound();
    return Results.Ok(url);
});


app.MapPut("/api/shorten/{code}" , async([FromRoute] string code , [FromBody]JsonElement request , AppDbContext ctx) =>
{
    if (request.TryGetProperty("url" , out _) && !String.IsNullOrWhiteSpace(code))
    {
        var newUrl = request.GetProperty("url").GetString();

        var found = await ctx.urls.FirstOrDefaultAsync(e => e.shortcode == code);

        if (found == null) return Results.NotFound();

        var t = new urls
        {
            url = newUrl,
            shortcode = code,
            updated_at = DateTime.Now,
            created_at = DateTime.Now
        };

        await ctx.urls.Where(e => e.shortcode == code).ExecuteUpdateAsync(p => p.SetProperty(s => s.url , t.url).SetProperty(u => u.updated_at , t.updated_at).SetProperty(o => o.created_at , t.created_at));

        await ctx.SaveChangesAsync(); 
        return Results.Ok(t);

    }

    return Results.NotFound();
});

app.MapDelete("/api/shorten/{code}" , async ([FromRoute] string code , AppDbContext ctx)=>
{
    await ctx.urls.Where(e => e.shortcode == code).ExecuteDeleteAsync();
    await ctx.SaveChangesAsync(); 
    return Results.NoContent();
});

app.MapGet("/api/shorten/{code}/stats" , async ([FromRoute] string code , AppDbContext ctx) =>
{
    var data = await ctx.urls.FirstOrDefaultAsync(e => e.shortcode == code);
    if (data == null) return Results.NotFound();
    return Results.Ok(data);
});

app.Run();

