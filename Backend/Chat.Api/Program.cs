using Chat.Application.Interface;
using Chat.Application.Service;
using Chat.Infrastructure.Data;
using Chat.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder=WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ChatDbContext>(Options =>
{
    Options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IUserRepository,UserRepository>();
builder.Services.AddScoped<IUserService,UserService>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddControllers();


var app=builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}

app.MapControllers();

app.Run();
