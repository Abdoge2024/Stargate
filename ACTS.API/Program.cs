using ACTS.API.Business.Data.DbStrContext;
using ACTS.API.Business.Repositories.Implementations;
using ACTS.API.Business.Repositories.interfaces;
using ACTS.API.Mapper;
using ACTS.API.Middleware;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

//// Add services Connection to the API
builder.Services.AddDbContext<StargateDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


// with the other services
builder.Services.AddScoped<IPerson, PersonRepository>();
builder.Services.AddScoped<IAstronaut, AstronautRepository>();
builder.Services.AddSingleton<IProcessLogger, ProcessLogger>();
builder.Services.AddAutoMapper(cfg =>
{

    cfg.AddProfile<ActsProfile>();
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<ProcessLoggingMiddleware>();

app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");   // the main address opens this page

//if (app.Environment.IsDevelopment())
//{
// app.MapOpenApi();
// app.MapScalarApiReference();   // test page at /scalar
//}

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