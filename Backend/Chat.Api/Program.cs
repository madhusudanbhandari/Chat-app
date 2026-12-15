using System.Text;
using Chat.Application.DTOs.Auth;
using Chat.Application.Interface;
using Chat.Application.Service;
using Chat.Infrastructure.Data;
using Chat.Infrastructure.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Chat.Infrastructure.Services;
using Chat.Api.ChatHub;
using Chat.Application.Mapping;
using Chat.Infrastructure.Storage;
using Minio;
using Chat.Infrastructure;
using Chat.Infrastructure.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Chat.Application.Events;


var builder=WebApplication.CreateBuilder(args);



var minioSettings=builder.Configuration.GetSection("MinIO")
                                        .Get<MinioSettings>()
                                            ?? throw new InvalidOperationException("MinIo configuration is missing");

if(string.IsNullOrWhiteSpace(minioSettings.AccessKey)||
    string.IsNullOrWhiteSpace(minioSettings.Endpoint)||
    string.IsNullOrWhiteSpace(minioSettings.BucketName)||
    string.IsNullOrWhiteSpace(minioSettings.SecretKey)){
    
    throw new InvalidOperationException("MinIo configuration contains missing value");
}

builder.Services.AddSingleton(minioSettings);

builder.Services.AddSingleton<IMinioClient>(_ =>
{
    return new MinioClient()
        .WithEndpoint(minioSettings.Endpoint)
        .WithCredentials(
            minioSettings.AccessKey,
            minioSettings.SecretKey
        )
        .WithSSL(minioSettings.UseSSL)
        .Build();
});

builder.Services.AddScoped<IFileStorageService,MinioFileStorageService>();





builder.Services.AddDbContext<ChatDbContext>(Options =>
{
    Options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IUserRepository,UserRepository>();
builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IProfileRepository,ProfileRepository>();
builder.Services.AddScoped<IProfileService,ProfileService>();
builder.Services.AddScoped<IMessageRepository,MessageRepository>();
builder.Services.AddScoped<IMessageService,MessageService>();
builder.Services.AddScoped<IPostRepository,PostRepository>();
builder.Services.AddScoped<IPostService,PostService>();
builder.Services.AddScoped<IFolderRepository,FolderRepository>();
builder.Services.AddScoped<IFolderService,FolderService>();
builder.Services.AddScoped<IFileRepository,FileRepository>();
builder.Services.AddScoped<IFileService,FileService>();
builder.Services.AddScoped<INotificationRepository,NotificationRepository>();
builder.Services.AddScoped<INotificationService,NotificationService>();

builder.Services.AddScoped<ICacheService, CacheService>();

builder.Services.AddScoped<IImageStorageService,CloudinaryImageStorageService>();

builder.Services.AddHttpClient<IAiChatService,AiChatService>();

builder.Services.AddSignalR();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddAutoMapper(cfg=>{} ,typeof(MappingProfile).Assembly);

var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>();

if (jwtSettings == null ||
    string.IsNullOrWhiteSpace(jwtSettings.Key))
{
    throw new InvalidOperationException(
        "JWT signing key is missing from configuration.");
}

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt")
);


// Authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.Key)
            ),

            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];

                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/chatHub"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });



builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Define JWT Bearer authentication
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token here."
    });

    // Apply JWT authentication globally to Swagger endpoints
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] =
                new List<string>()
        });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", builder =>
    {
        builder.WithOrigins("http://localhost:4200")
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddControllers();


builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration
        =builder.Configuration.GetConnectionString("Redis");

    options.InstanceName="ChatApp";
});

var app=builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}
app.UseCors("AngularPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<ChatHub>("/chathub");

var rabbitConnection=app.Services.GetRequiredService<IRabbitMQConnection>();
var isConnected=await rabbitConnection.IsConnectedAsync();

Console.WriteLine($"RabbitMQConnected : {isConnected}");


app.MapPost("/test-rabbitmq", async (
    IMessagePublisher publisher,
    CancellationToken cancellationToken) =>
{
    var fileEvent = new FileUploadedEvent
    {
        FileId = 101,
        FileName = "document.pdf",
        StorageKey = "uploads/document.pdf",
        UploadedBy = 1
    };

    await publisher.PublicAsync(
        fileEvent,
        "file.uploaded",
        cancellationToken
    );

    return Results.Ok(new
    {
        Message = "FileUploaded event published successfully",
        fileEvent.EventId
    });
});


app.Run();
