using System;
using System.Text;
using OrderSystem.entities.enums;

namespace OrderSystem.entities;

public class Order
{
    public DateTimeOffset Moment { get; init; } = DateTimeOffset.Now.ToUniversalTime();
    public OrderStatus Status { get; set; }
    private Client _client;
    private List<OrderItem> _items = new List<OrderItem>();

    public Order(OrderStatus status, Client client)
    {
        Status = status;
        _client = client;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("ORDER SUMMARY:");
        sb.AppendLine($"Order moment: {ShowLocalTime()}");
        sb.AppendLine($"Order status: {Status}");
        sb.AppendLine(_client.ToString());
        sb.AppendLine("Order Items: ");
        foreach (OrderItem item in _items)
        {
            sb.AppendLine(item.ToString());
        }
        sb.AppendLine($"Total price: ${Total().ToString("F2")}");
        return sb.ToString();
    }

    public void AddItem(OrderItem item)
    {
        _items.Add(item);
    }

    public void RemoveItem(OrderItem item)
    {
        _items.Remove(item);
    }

    public decimal Total()
    {
        decimal total = 0.0m;

        foreach (OrderItem singleItem in _items)
        {
            total += singleItem.Quantity * singleItem.Product.Price;
        }

        return total;
    }

    public string ShowLocalTime()
    {
        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        return TimeZoneInfo.ConvertTime(Moment, zone).ToString("dd/MM/yyyy HH:mm:ss");
    }
}
