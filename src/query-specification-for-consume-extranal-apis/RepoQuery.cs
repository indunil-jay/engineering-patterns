using System.Data;

namespace query_specification_for_consume_extranal_apis;

public class RepoQuery
{
   private readonly RepoSort? _sort = null;
   private  readonly bool _ascending = false;
   private readonly RepoFilter[] _filters = [];
   
   public RepoQuery() {}
   
   
   private RepoQuery(RepoFilter[] filters, RepoSort? sort, bool ascending)=> (_filters, _sort, _ascending) = (filters, sort, ascending);
   
   public RepoQuery Where (RepoFilter other) => new([.. _filters,other], _sort, _ascending);
   public RepoQuery SortBy(RepoSort sort) => new(_filters, sort, true);
   public RepoQuery SortByDescending(RepoSort sort) => new(_filters, sort, false);
   
   

   internal bool HasSortOrder => _sort is not null;
   internal string SortClause => _sort is null ? string.Empty : $"sort={Uri.EscapeDataString(_sort.Field)}";
   internal string OrderClause => _ascending ?"order=asc" :"order=desc";
   
   internal bool HasQuery => _filters.Length > 0;
   internal string QueryClause =>  _filters.Length == 0 ? string.Empty : $"q={string.Join("+", _filters.Select(f => f.Field))}";
}

public class RepoFilter
{
   internal string Field { get; set; }
   
   private RepoFilter(string field) => Field = field;

   public static RepoFilter Language(string language) => new($"language:{Uri.EscapeDataString(language)}");
   public static RepoFilter Stars (int minStars)=> new($"stars:>{minStars}");
   public static RepoFilter NamePart(string name) => new($"{Uri.EscapeDataString(name)} in:name");
   public static RepoFilter DescriptionPart(string name)=> new($"{Uri.EscapeDataString(name)} in:description");
}

public class RepoSort
{
   internal string Field { get; }
   private RepoSort(string field) => Field = field;
   
   public static RepoSort Stars=> new("stars");
   public static RepoSort Forks => new("forks");
   public static RepoSort LastModified=>new("updated");
}

