using Marketplace.Infrastructure.Data;
using dotenv.net;
using Microsoft.EntityFrameworkCore;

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

        builder.Configuration.AddEnvironmentVariables();

        var dbHost = builder.Configuration["DB_HOST"] ?? "localhost";
        var dbPort = builder.Configuration["DB_PORT"] ?? "5432";
        var dbName = builder.Configuration["DB_NAME"] ?? "astronn_market";
        var dbUser = builder.Configuration["DB_USER"] ?? "astronn_user";
        var dbPass = builder.Configuration["DB_PASSWORD"];

        string postgresConnectionString = $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPass};Maximum Pool Size=50;CommandTimeout=30;Include Error Detail=true;Enlist=true;";

        builder.Services.AddDbContext<AppDbContext>(
            options => options.UseNpgsql(postgresConnectionString,
                npgsqlOptions => npgsqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName))
        );


        var app = builder.Build();

        app.Run();
    }
}