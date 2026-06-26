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

        // Retrieve token from command argument or fallback to environment variables
        var token = settings.Token 
                    ?? Environment.GetEnvironmentVariable("GITHUB_TOKEN") 
                    ?? Environment.GetEnvironmentVariable("GITHUB_PAT")
                    ?? Environment.GetEnvironmentVariable("GH_TOKEN");

        if (!string.IsNullOrEmpty(token))
        {
            AnsiConsole.MarkupLine("[yellow]Using GitHub authentication token...[/]");
            _githubApiClient.setToken(token);
        }
        else
        {
            AnsiConsole.MarkupLine("[grey]No authentication token provided. Operating under anonymous rate limits.[/]");
        }

        var table = new Table();
        new List<string> { "#", "Repo Name", "Owner", "Language", "Last Modified", "Stars", "Forks" }
            .ForEach(header => table.AddColumn($"[bold]{header}[/]"));
            
        AnsiConsole.MarkupLine("[yellow]Fetching repositories...[/]");
        var repoCount = 0;
        var limit = settings.Rows ?? 20;

        var query = new RepoQuery().Where(RepoFilter.Language("F#")).Where(RepoFilter.Stars(10))
            .SortByDescending(RepoSort.Forks);

        try
        {
            await foreach (var repo in _githubApiClient.QueryReposAsync(query,cancellationToken))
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

            if (repoCount == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No repositories found matching the search criteria.[/]");
                return 0;
            }

            AnsiConsole.WriteLine(); 
            AnsiConsole.Write(table); 
            return 0;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[red]Error: Access forbidden. You may have hit GitHub's API rate limit.[/]");
            AnsiConsole.MarkupLine("[yellow]Please provide a GitHub Personal Access Token (PAT) using the --token option or by setting the GITHUB_TOKEN environment variable.[/]");
            return 1;
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[red]Error fetching repositories: {ex.Message}[/]");
            return 1;
        }
    }
}
