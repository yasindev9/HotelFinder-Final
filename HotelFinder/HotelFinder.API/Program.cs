using HotelFinder.Business.Abstract;
using HotelFinder.Business.Concrete;
using HotelFinder.DataAccess.Abstract;
using HotelFinder.DataAccess.Concrete;
using HotelFinder.DataAccess;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------
// ConfigureServices kýsmý
// -----------------------------

// DbContext'i ekle
builder.Services.AddDbContext<HotelDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers
builder.Services.AddControllers();

// Business ve Repository servisleri 
builder.Services.AddScoped<IHotelService, HotelManager>();
builder.Services.AddScoped<IHotelRepository, HotelRepository>();

// Swagger/NSwag konfigürasyonu
builder.Services.AddSwaggerDocument(config =>
{
    config.PostProcess = (doc =>
    {
        doc.Info.Title = "All Hotels API";
        doc.Info.Version = "1.0.13v";
        doc.Info.Contact = new NSwag.OpenApiContact()
        {
            Name = "Yasin Durak",
            Url = "https://www.linkedin.com/in/yasin-durak-22a787217/",
            Email = "ydurak328@gmail.com"
        };
    });
});

var app = builder.Build();

// -----------------------------
// Configure kýsmý
// -----------------------------

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();