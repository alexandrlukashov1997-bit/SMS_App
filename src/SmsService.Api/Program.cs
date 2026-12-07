using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using SmsService.Api.Errors;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Mappings;
using SmsService.Application.Models;
using SmsService.Infrastructure;
using SmsService.Infrastructure.Data;
using SmsService.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpClient<ISmsGateway, MessageBirdSmsGateway>(client =>
{
    var baseUrl = builder.Configuration["MessageBird:BaseUrl"]
        ?? throw new InvalidOperationException("Configure the 'MessageBird:BaseUrl' setting.");
    client.BaseAddress = new Uri(baseUrl, UriKind.Absolute);
    client.Timeout = TimeSpan.FromSeconds(20);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    AllowAutoRedirect = false
});

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SmsService API", Version = "v1" });
});
builder.Services.AddAutoMapper(_ => { }, typeof(CustomerMappingProfile));

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
