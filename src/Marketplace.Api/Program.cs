using Marketplace.Infrastructure.Data;
using dotenv.net;
using Microsoft.EntityFrameworkCore;
using Marketplace.Api.Endpoints.Customers;
using Marketplace.Application.Features.Customers.Create;
using Marketplace.Api.Endpoints.Customers.Requests.Validation;
using Marketplace.Application.Interfaces;

namespace Marketplace.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var baseDirectory = AppContext.BaseDirectory;
        var envPath = Path.GetFullPath(Path.Combine(baseDirectory, "../../../../../docker/.env"));

        DotEnv.Load(options: new DotEnvOptions(
            envFilePaths: [envPath ],
            ignoreExceptions: false
        ));

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Configuration.AddEnvironmentVariables();

        var dbHost = builder.Configuration["DB_HOST"] ?? "localhost";
        var dbPort = builder.Configuration["DB_PORT"] ?? "5432";
        var dbName = builder.Configuration["DB_NAME"] ?? "astronn_market";
        var dbUser = builder.Configuration["DB_USER"] ?? "astronn_user";
        var dbPass = builder.Configuration["DB_PASSWORD"];

        string postgresConnectionString = $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPass};Maximum Pool Size=50;CommandTimeout=30;Include Error Detail=true;Enlist=true;";

        builder.Services.AddDbContext<AppDbContext>(
            options => options.UseNpgsql(postgresConnectionString)
        );

        builder.Services.AddScoped<IAppDbContext>(
            sp => sp.GetRequiredService<AppDbContext>()
        );

        builder.Services.AddScoped<CreateCustomerHandler>();
        builder.Services.AddScoped<CreateCustomerValidator>();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.MapCustomerEndpoints();

        app.Run();
    }
}