using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using ACTS.API.Business.Data.DbStrContext;

var builder = WebApplication.CreateBuilder(args);

//// Add services Connection to the API
builder.Services.AddDbContext<StargateDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();   // test page at /scalar
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseCors(optios =>
{
    optios.AllowAnyHeader();
    optios.AllowAnyOrigin();
    optios.AllowAnyMethod();
});
ApplyMigration();

app.Run();

//this is just for temp to keep adding dummy data 
void ApplyMigration()
{
    using (var scope = app.Services.CreateScope())
    {
        var db_ = scope.ServiceProvider.GetRequiredService<StargateDbContext>();
        if (db_.Database.GetPendingMigrations().Count() > 0)
        {
            db_.Database.Migrate();
        }
    }
}