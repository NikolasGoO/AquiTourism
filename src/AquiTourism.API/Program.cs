using AquiTourism.API.Configuration;
using AquiTourism.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine(builder.Configuration.GetConnectionString("DefaultConnection"));

builder.Host.ConfigureSerilog();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.ConfigureStartupConfiuration(builder.Configuration);

var app = builder.Build();

app.UseStartupConfiguration(); 

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AquiTourismDbContext>();
    dbContext.Database.Migrate();
    AquiTourismDbContextSeed.SeedMasterUser(dbContext);
}

app.Run();
