using Application.Contracts;
using Application.Services;
using Infrastructure.Export;
using Infrastructure.ML;
using Infrastructure.Persistence;
using Infrastructure.Receipts;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
});

builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();
builder.Services.AddScoped<IExportService, ExportService>();
builder.Services.AddScoped<BudgetAlertService>();

// ML model as singleton (trained at startup)
builder.Services.AddSingleton(sp =>
{
    var model = new CategoryModel();
    var path = Path.Combine(AppContext.BaseDirectory, "data", "category-training.csv");
    if (File.Exists(path))
        model.Train(path);
    return model;
});

// Receipt scanner using tessdata folder placed in Api output
builder.Services.AddScoped<IReceiptScanner>(sp =>
{
    var model = sp.GetRequiredService<CategoryModel>();
    var tessDataPath = Path.Combine(AppContext.BaseDirectory, "tessdata");
    return new TesseractReceiptScanner(model, tessDataPath);
});
builder.Services.AddCors(o =>
{
    o.AddPolicy("blazor", p =>
        p.WithOrigins(
                "http://localhost:5265",
                "https://localhost:5265",
                "http://localhost:7177",
                "https://localhost:7177"
            )
         .AllowAnyHeader()
         .AllowAnyMethod());
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); // applies migrations and creates tables
}


app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.UseCors("blazor");
app.Run();