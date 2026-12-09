namespace SteelCityAIBuildathon.Shared.Services;

internal sealed class WorkshopSort(string? initialColumn = null)
{
    private static readonly IComparer<IComparable> Keys = Comparer<IComparable>.Create((left, right) =>
        left is string first && right is string second
            ? StringComparer.OrdinalIgnoreCase.Compare(first, second)
            : Comparer<IComparable>.Default.Compare(left, right));

    internal string? Column { get; private set; } = initialColumn;
    internal bool Descending { get; private set; }

    internal void Select(string column)
    {
        Descending = Column == column && !Descending;
        Column = column;
    }

    internal IEnumerable<T> Apply<T>(IEnumerable<T> rows, Func<T, string, IComparable> key)
    {
        if (Column is not { } column)
        {
            return rows;
        }

        return Descending
            ? rows.OrderByDescending(row => key(row, column), Keys)
            : rows.OrderBy(row => key(row, column), Keys);
    }

    internal static IComparable OrderKey(WorkshopOrder order, string column) => column switch
    {
        "date" => order.Date,
        "product" => order.Product,
        "quantity" => order.Quantity,
        "total" => order.Total,
        "status" => order.Status,
        _ => order.Id
    };

    internal static IComparable MessageKey(WorkshopMessage message, string column) => column switch
    {
        "channel" => message.Channel,
        "queue" => message.Queue,
        _ => message.Subject
    };
}
