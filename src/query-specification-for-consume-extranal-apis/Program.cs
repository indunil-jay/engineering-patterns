using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli;
using query_specification_for_consume_extranal_apis;

var serviceCollection = new ServiceCollection();

// Register the HttpClient and the GithubApiClient
serviceCollection.AddHttpClient<GithubApiClient>();

// Register TypeRegistrar to hook Microsoft.Extensions.DependencyInjection with Spectre.Console
var registrar = new TypeRegistrar(serviceCollection);

// Set ReposCommand as the default command so it runs automatically
var app = new CommandApp<ReposCommand>(registrar);

app.Configure(config =>
{
    config.SetApplicationName("query-specification-for-consume-extranal-apis");
});

return await app.RunAsync(args);
