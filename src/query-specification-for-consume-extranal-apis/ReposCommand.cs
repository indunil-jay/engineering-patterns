using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console;
using Spectre.Console.Cli;

namespace query_specification_for_consume_extranal_apis;

public class ReposCommand : AsyncCommand<ReposCommand.Settings>
{
    private readonly GithubApiClient _githubApiClient;

    public ReposCommand(GithubApiClient githubApiClient)
    {
        _githubApiClient = githubApiClient;
    }

    public class Settings : CommandSettings
    {
        [CommandOption("--token")]
        [Description("The Github PAT to authenticate request (optional).")]
        public string? Token { get; init; }

        [CommandOption("--rows")]
        [Description("The maximum number of repositories to display.(optional; default: 20).")]
        public int? Rows { get; init; } = 20;
    }

    protected override async Task<int> ExecuteAsync([NotNull] CommandContext context, [NotNull] Settings settings, CancellationToken cancellationToken)
    {
        AnsiConsole.MarkupLine("[green]Executing 'repos' command...[/]");

        if (!string.IsNullOrEmpty(settings.Token))
        {
            AnsiConsole.MarkupLine("[yellow]Using provided token...[/]");
            _githubApiClient.setToken(settings.Token);
        }

        var table = new Table();
        new List<string> { "#", "Repo Name", "Owner", "Language", "Last Modified", "Stars", "Forks" }
            .ForEach(header => table.AddColumn($"[bold]{header}[/]"));
            
        AnsiConsole.MarkupLine("[yellow]Fetching repositories...[/]");
        var repoCount = 0;
        var limit = settings.Rows ?? 20;

        await foreach (var repo in _githubApiClient.QueryReposAsync())
        {
            repoCount++;
            table.AddRow(
                repoCount.ToString(),
                repo.Name,
                repo.Owner,
                repo.Language ?? "[grey]N/A[/]",
                repo.LastModified.ToString("yyyy-MM-dd HH:mm:ss"),
                repo.StarsCount.ToString("N0"),
                repo.ForksCount.ToString("N0")
            );
            
            if (repoCount >= limit)
            {
                break;
            }
        }
        
        AnsiConsole.WriteLine(); 
        AnsiConsole.Write(table); 
        return 0;
    }
}
