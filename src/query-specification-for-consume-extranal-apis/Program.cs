using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli;
using query_specification_for_consume_extranal_apis;

var serviceCollection = new ServiceCollection();

// Register the HttpClient and the GithubApiClient
serviceCollection.AddHttpClient<GithubApiClient>();

// Register TypeRegistrar to hook Microsoft.Extensions.DependencyInjection with Spectre.Console
var registrar = new TypeRegistrar(serviceCollection);
var app = new CommandApp(registrar);

app.Configure(config =>
{
    // Register the repos command
    config.AddCommand<ReposCommand>("repos")
        .WithDescription("Fetch and display popular C# repositories from GitHub.");
});

return await app.RunAsync(args);
