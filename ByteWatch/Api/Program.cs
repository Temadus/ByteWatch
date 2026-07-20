using System.Text.Json.Serialization;
using ByteWatch.Api.Interfaces;
using ByteWatch.Api.Service;
using ByteWatch.Api.Database;
using ByteWatch.Api.Repositories;
using ByteWatch.Api.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ByteWatchDbContext>(options =>
{
    options.UseSqlite("Data Source=ByteWatch.db");
});

builder.Services
    .AddIdentityCore<ApplicationUser>()
    .AddEntityFrameworkStores<ByteWatchDbContext>();
builder.Services.AddScoped<IMediaRepository, MediaRepository>();
builder.Services.AddScoped<IMediaService, MediaService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()
        );
    });

builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ByteWatchDbContext>();
    
    DbInitializer.Initialize(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();
app.Run();
