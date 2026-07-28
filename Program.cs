using Azure.Identity;
using CaseManagement.Api.Configuration;
using CaseManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine(
    $"Environment: {builder.Environment.EnvironmentName}");

Console.WriteLine(
    $"Dataverse URL: {builder.Configuration["Dataverse:Url"]}");

Console.WriteLine(
    $"Dataverse ClientId: {builder.Configuration["Dataverse:ClientId"]}");

Console.WriteLine(
    $"KeyVault URL: {builder.Configuration["KeyVault:Url"]}");

// Azure Key Vault
var keyVaultUrl = builder.Configuration["KeyVault:Url"];

if (!string.IsNullOrWhiteSpace(keyVaultUrl))
{
    builder.Configuration.AddAzureKeyVault(
        new Uri(keyVaultUrl),
        new DefaultAzureCredential());
}

// Dataverse configuration
builder.Services.Configure<DataverseOptions>(
    builder.Configuration.GetSection("Dataverse"));

// Dataverse service client factory
builder.Services.AddSingleton<
    DataverseServiceClientFactory>();

// Account service
builder.Services.AddScoped<AccountService>();

// ASP.NET Core
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();