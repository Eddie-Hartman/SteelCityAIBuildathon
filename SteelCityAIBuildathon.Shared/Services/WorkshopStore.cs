using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace SteelCityAIBuildathon.Shared.Services;

internal sealed record WorkshopOrder(string Id, string Date, string Product, int Quantity, decimal UnitPrice, string Status)
{
    public decimal Total => Quantity * UnitPrice;
}

internal static class WorkshopStore
{
    private const string OrdersKey = "salty-pawz.workshop.orders.v1";
    private const string MessagesKey = "salty-pawz.workshop.messages.v1";

    internal static async Task<List<WorkshopOrder>> ReadOrdersAsync(IJSRuntime js)
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", OrdersKey);
        return json is null ? [.. SeedOrders] : JsonSerializer.Deserialize(json, WorkshopJson.Default.ListWorkshopOrder) ?? [];
    }

    internal static async Task<List<WorkshopMessage>> ReadMessagesAsync(IJSRuntime js)
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", MessagesKey);
        return json is null ? [.. WorkshopInbox.Messages] : JsonSerializer.Deserialize(json, WorkshopJson.Default.ListWorkshopMessage) ?? [];
    }

    internal static ValueTask SaveOrdersAsync(IJSRuntime js, List<WorkshopOrder> orders) =>
        js.InvokeVoidAsync("localStorage.setItem", OrdersKey, JsonSerializer.Serialize(orders, WorkshopJson.Default.ListWorkshopOrder));

    internal static ValueTask SaveMessagesAsync(IJSRuntime js, List<WorkshopMessage> messages) =>
        js.InvokeVoidAsync("localStorage.setItem", MessagesKey, JsonSerializer.Serialize(messages, WorkshopJson.Default.ListWorkshopMessage));

    private static readonly WorkshopOrder[] SeedOrders =
    [
        new("SP-40312", "2026-11-02", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40313", "2026-11-02", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40314", "2026-11-02", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40315", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40316", "2026-11-02", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40317", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40318", "2026-11-02", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40319", "2026-11-02", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40320", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40321", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40322", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40323", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40324", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40325", "2026-11-02", "Bison Bites", 3, 21m, "Shipped"),
        new("SP-40326", "2026-11-02", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40327", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40328", "2026-11-02", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40329", "2026-11-02", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40330", "2026-11-02", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40331", "2026-11-02", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40332", "2026-11-02", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40333", "2026-11-02", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40334", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40335", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40336", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40337", "2026-11-03", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40338", "2026-11-03", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40339", "2026-11-03", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40340", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40341", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40342", "2026-11-03", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40343", "2026-11-03", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40344", "2026-11-03", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40345", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40346", "2026-11-03", "Lamb Lovies", 2, 24m, "Shipped"),
        new("SP-40347", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40348", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40349", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40350", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40351", "2026-11-03", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40352", "2026-11-03", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40353", "2026-11-03", "Lamb Lovies", 3, 24m, "Shipped"),
        new("SP-40354", "2026-11-03", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40355", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40356", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40357", "2026-11-04", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40358", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40359", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40360", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40361", "2026-11-04", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40362", "2026-11-04", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40363", "2026-11-04", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40364", "2026-11-04", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40365", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40366", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40367", "2026-11-04", "Lamb Lovies", 2, 24m, "Shipped"),
        new("SP-40368", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40369", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40370", "2026-11-04", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40371", "2026-11-04", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40372", "2026-11-04", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40373", "2026-11-04", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40374", "2026-11-04", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40375", "2026-11-05", "Party Pooch", 3, 20m, "Shipped"),
        new("SP-40376", "2026-11-05", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40377", "2026-11-05", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40378", "2026-11-05", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40379", "2026-11-05", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40380", "2026-11-05", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40381", "2026-11-05", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40382", "2026-11-05", "Bison Bites", 3, 21m, "Shipped"),
        new("SP-40383", "2026-11-05", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40384", "2026-11-05", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40385", "2026-11-05", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40386", "2026-11-05", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40387", "2026-11-05", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40388", "2026-11-05", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40389", "2026-11-05", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40390", "2026-11-05", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40391", "2026-11-05", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40392", "2026-11-05", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40393", "2026-11-05", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40394", "2026-11-05", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40395", "2026-11-05", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40396", "2026-11-05", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40397", "2026-11-06", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40398", "2026-11-06", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40399", "2026-11-06", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40400", "2026-11-06", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40401", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40402", "2026-11-06", "Lamb Lovies", 2, 24m, "Shipped"),
        new("SP-40403", "2026-11-06", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40404", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40405", "2026-11-06", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40406", "2026-11-06", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40407", "2026-11-06", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40408", "2026-11-06", "Lamb Lovies", 2, 24m, "Shipped"),
        new("SP-40409", "2026-11-06", "Party Pooch", 3, 20m, "Shipped"),
        new("SP-40410", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40411", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40412", "2026-11-06", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40413", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40414", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40415", "2026-11-06", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40416", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40417", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40418", "2026-11-06", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40419", "2026-11-06", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40420", "2026-11-06", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40421", "2026-11-07", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40422", "2026-11-07", "Chicken Cuties", 3, 15m, "Shipped"),
        new("SP-40423", "2026-11-07", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40424", "2026-11-07", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40425", "2026-11-07", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40426", "2026-11-07", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40427", "2026-11-07", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40428", "2026-11-07", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40429", "2026-11-07", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40430", "2026-11-07", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40431", "2026-11-07", "Party Pooch", 3, 20m, "Shipped"),
        new("SP-40432", "2026-11-07", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40433", "2026-11-07", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40434", "2026-11-07", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40435", "2026-11-07", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40436", "2026-11-07", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40437", "2026-11-07", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40438", "2026-11-07", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40439", "2026-11-07", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40440", "2026-11-07", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40441", "2026-11-08", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40442", "2026-11-08", "Chicken Cuties", 2, 15m, "Shipped"),
        new("SP-40443", "2026-11-08", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40444", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40445", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40446", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40447", "2026-11-08", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40448", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40449", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40450", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40451", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40452", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40453", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40454", "2026-11-08", "Party Pooch", 2, 20m, "Shipped"),
        new("SP-40455", "2026-11-08", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40456", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40457", "2026-11-08", "Lamb Lovies", 1, 24m, "Shipped"),
        new("SP-40458", "2026-11-08", "Bison Bites", 1, 21m, "Shipped"),
        new("SP-40459", "2026-11-08", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40460", "2026-11-08", "Party Pooch", 1, 20m, "Shipped"),
        new("SP-40461", "2026-11-08", "Chicken Cuties", 1, 15m, "Shipped"),
        new("SP-40462", "2026-11-08", "Chicken Cuties", 1, 15m, "Shipped")
    ];
}

[JsonSourceGenerationOptions(IgnoreReadOnlyProperties = true)]
[JsonSerializable(typeof(List<WorkshopOrder>))]
[JsonSerializable(typeof(List<WorkshopMessage>))]
internal sealed partial class WorkshopJson : JsonSerializerContext;
