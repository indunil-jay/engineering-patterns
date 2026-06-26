namespace query_specification_for_consume_extranal_apis;

public class Repo
{
    public required string Name { get; init; }
    public required string Owner { get; init; }
    public string? Language { get; init; }
    public DateTime LastModified { get; init; }
    public int StarsCount { get; init; }
    public int ForksCount { get; init; }
}