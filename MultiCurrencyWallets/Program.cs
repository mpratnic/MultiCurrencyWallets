using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MultiCurrencyWallets.Configuration;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Repository;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services;
using MultiCurrencyWallets.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add database context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<NbpApiOptions>(
    builder.Configuration.GetSection(NbpApiOptions.ConfigSection));
builder.Services.Configure<BrokerOptions>(
    builder.Configuration.GetSection("Broker"));

// Add HTTP client factory
builder.Services.AddHttpClient("NbpApi", client =>
{
    var nbpOptions = builder.Configuration.GetSection(NbpApiOptions.ConfigSection).Get<NbpApiOptions>();
    client.BaseAddress = new Uri(nbpOptions?.BaseUrl ?? "http://api.nbp.pl/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddControllers();

// Register repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ICurrencyRateRepository, CurrencyRateRepository>();
builder.Services.AddScoped<IWalletCurrencyRepository, WalletCurrencyRepository>();
builder.Services.AddScoped<IImportLogRepository, ImportLogRepository>();
builder.Services.AddScoped<IBrokerRepository, BrokerRepository>();

// Add services to the container.
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<ICurrencyRateService, CurrencyRateService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<INbpImportService, NbpImportService>();
builder.Services.AddScoped<IBrokerService, BrokerService>();
builder.Services.AddScoped<IWalletCurrencyService, WalletCurrencyService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Multi Currency Wallets API", Version = "v1" });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Multi Currency Wallets API 1.0.0");
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
