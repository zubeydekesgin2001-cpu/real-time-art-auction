using MyApp.Components;
using MyApp.Hubs;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Services;
using MyApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<AuctionTimerService>();
builder.Services.AddHostedService<AuctionBackgroundService>();

builder.Services.AddSignalR();

builder.Services.AddDbContext<AuctionDbContext>(options =>
    options.UseSqlite("Data Source=auction.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AuctionDbContext>();

    context.Database.EnsureCreated();

    if (!context.Artworks.Any())
    {
        context.Artworks.Add(new Artwork
        {
            Title = "Starry Night",
            Description = "Vincent van Gogh's famous painting",
            ImageUrl = "",
            StartingPrice = 1000
        });

        context.SaveChanges();
    }

    if (!context.Auctions.Any())
    {
        var artwork = context.Artworks.First();

        context.Auctions.Add(new Auction
        {
            ArtworkId = artwork.Id,
            CurrentPrice = artwork.StartingPrice,
            EndTime = DateTime.UtcNow.AddMinutes(5),
            IsFinished = false
        });

        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHub<DrawingHub>("/drawingHub");
app.MapHub<AuctionHub>("/auctionHub");

app.Run();