using dotenv.net;

namespace Marketplace.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var baseDirectory = AppContext.BaseDirectory;
        var envPath = Path.GetFullPath(Path.Combine(baseDirectory, "../../../../docker/.env"));

        DotEnv.Load(options: new DotEnvOptions(
            envFilePaths: [envPath ],
            ignoreExceptions: false
        ));

        var builder = WebApplication.CreateBuilder(args);

        builder.Configuration.AddEnvironmentVariables();

        var app = builder.Build();

        app.Run();
    }
}