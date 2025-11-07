using Microsoft.EntityFrameworkCore;
using ReynesRecipe.EntityFramework;
using ReynesRecipe.Contracts;
using ReynesRecipe.Services;
using ReynesRecipe.MySql;

var builder = WebApplication.CreateBuilder(args);

// MySQL 8.1 (Pomelo)
builder.Services.AddDbContext<DefaultDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

// Dependency Injection
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<ICommentService, CommentService>();

builder.Services.AddRazorPages();

var app = builder.Build();

app.MapRazorPages();

app.Run();
