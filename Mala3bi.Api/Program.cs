using Mala3bi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Mala3bi.Core.Interfaces;
using Mala3bi.Core.Services;
using Mala3bi.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("Default"),
npgsql => npgsql.MigrationsAssembly("Mala3bi.Infrastructure")));

var app = builder.Build();

var damascus = TimeZoneInfo.FindSystemTimeZoneById("Asia/Damascus");
builder.Services.AddSingleton(damascus);
builder.Services.AddSingleton(new SlotCalculator(damascus));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IFieldService, FieldService>();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
