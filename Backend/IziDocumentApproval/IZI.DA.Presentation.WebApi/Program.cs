using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Implement;
using IZI.DA.Application.Implement.Hubs;
using IZI.DA.Application.Implement.Services;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation;
using IZI.DA.Presentation.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using Serilog;
using System.Text;
using System.Threading.Channels;

const string myAllowSpecificOrigins = "_myAllowSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

var allowedOrigins = builder.Configuration.GetSection("AllowedCorsOrigins").Get<string[]>();

// Add SignalR
builder.Services.AddSignalR();

// Add services to the container.
builder.Services.RegisterServices();

// Add services to the container.
builder.Services.ValidationRegisterServices();

//add cors
builder.Services.AddCors(options =>
{
    options.AddPolicy(myAllowSpecificOrigins,
        policy =>
        {
            policy
                .WithOrigins(allowedOrigins!)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .SetIsOriginAllowed(_ => true);
        });
});

// Add services to the container.
var logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();


builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// add Email
builder.Services.AddSingleton(Channel.CreateUnbounded<EmailMessage>());
builder.Services.AddSingleton<IEmailQueueService, EmailQueueService>();
builder.Services.AddHostedService<EmailBackgroundService>();
builder.Services.AddHostedService<ScheduledEmailService>();
builder.Services.AddHostedService<ScheduledReportService>();
builder.Services.AddHostedService<EmailReaderService>();
builder.Services.AddHostedService<WeeklyTaskReminderJob>();
builder.Services.AddSingleton<SearchIndexService>();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 1000 * 1024 * 1024;  // 1000MB
    o.ValueLengthLimit = int.MaxValue;
    o.MultipartHeadersLengthLimit = int.MaxValue;
});

// Kestrel limits
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 1000 * 1024 * 1024; // 1000MB
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    var key = Encoding.ASCII.GetBytes(AppSettings.SecretKey);

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            // nhận token từ query khi dùng SignalR
            var accessToken = context.Request.Query["access_token"];

            if (!string.IsNullOrEmpty(accessToken) &&
                context.HttpContext.Request.Path.StartsWithSegments("/hubs/notification") &&
                context.HttpContext.Request.Path.StartsWithSegments("/hubs/comment")
                )
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});



var app = builder.Build();

// xem file
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Attachments")
    ),
    RequestPath = "/Attachments",
    ServeUnknownFileTypes = true
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

//UseMiddleware
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors(myAllowSpecificOrigins);

//useAuthentication
app.UseAuthentication();
app.UseAuthorization();

// Map hub
app.MapHub<NotificationHub>("/hubs/notification");
app.MapHub<CommentHub>("/hubs/comment");


app.MapControllers();
app.Run();