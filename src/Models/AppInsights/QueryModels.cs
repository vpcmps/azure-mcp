namespace AzureMcp.Models.AppInsights;

internal record LogsQueryResult(
    string QueryText,
    List<QueryTable> Tables,
    string? ErrorMessage = null);

internal record QueryTable(
    string Name,
    List<QueryColumn> Columns,
    List<List<object?>> Rows);

internal record QueryColumn(
    string Name,
    string Type);
