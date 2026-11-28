namespace LibraryDomain;

public sealed record Order(int Id, string Status, decimal Total);

public sealed class OrderManagement
{
    private readonly Dictionary<int, Order> _orders = new();
    private int _nextId = 1;

    public Order Create(decimal total)
    {
        if (total <= 0) throw new ArgumentOutOfRangeException(nameof(total));
        var order = new Order(_nextId++, "Created", total);
        _orders.Add(order.Id, order);
        return order;
    }

    public Order Update(int id, decimal total)
    {
        if (total <= 0) throw new ArgumentOutOfRangeException(nameof(total));
        if (!_orders.TryGetValue(id, out var old)) throw new KeyNotFoundException();
        if (old.Status == "Cancelled") throw new InvalidOperationException("Cancelled order cannot be changed");
        var updated = old with { Total = total };
        _orders[id] = updated;
        return updated;
    }

    public void Cancel(int id)
    {
        if (!_orders.TryGetValue(id, out var old)) throw new KeyNotFoundException();
        if (old.Status == "Cancelled") throw new InvalidOperationException("Already cancelled");
        _orders[id] = old with { Status = "Cancelled" };
    }

    public string GetStatus(int id) =>
        _orders.TryGetValue(id, out var order) ? order.Status : throw new KeyNotFoundException();
}
