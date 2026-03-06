using EmployeeManagementAPI.Model;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//cors policy
builder.Services.AddCors(opt=>
{
    opt.AddPolicy("Allowall", policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });
});
//registering dbcontext class to intitiate sqlconnection
builder.Services.AddDbContext<EmployeeDbContext>(options =>

options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeDbCon"))
);





var app = builder.Build();

// Configure the HTTP request pipeline.


// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseCors("Allowall");

app.UseAuthorization();

app.MapControllers();

app.Run();
