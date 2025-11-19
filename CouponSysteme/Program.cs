using CouponSysteme.Data;
using CouponSysteme.Grpc;
using CouponSysteme.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<DiscountDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? "Data Source=discountcodes.db"));


builder.Services.AddGrpc();
builder.Services.AddScoped<DiscountCodeService>();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DiscountDbContext>();
    dbContext.Database.Migrate();
}


app.MapGrpcService<DiscountGrpcService>();


app.MapGet("/", () => "Communication must be done via a gRPC client.");

app.Run();
