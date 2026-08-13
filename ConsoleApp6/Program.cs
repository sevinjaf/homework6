Console.WriteLine("Hello, World!");
using System;
using System.Text; 
class Order
{
    public int Id;
    public string ProductName;
    public int Count;
    public int Price;

    public Order(int id, string productName, int price)
    {
        Id = id;
        ProductName = productName;
        Price = price;
        Count = 1;
    }

    public Order(int id, string productName, int count, int price)
    {
        Id = id;
        ProductName = productName;
        Count = count;
        Price = price;
    }
    public int GetTotalPrice()
    {
        return Count * Price
    }

    public void IncreaseCount(int n = 1)
    {
        Count += n;
    }

    public override string ToString()
    {
        return $"Sifariş ID: {Id}\n" +
               $"Məhsul: {ProductName}\n" +
               $"Sayı: {Count}\n" +
               $"Qiymət: {Price} AZN\n" +
               $"Ümumi Məbləğ: {GetTotalPrice()} AZN";
    }

    public void ChangePrice(int newPrice, out int diff)
    {
        diff = newPrice - Price;
        Price = newPrice;
    }
}
class OnlineOrder : Order
{
    public int Distance;

    public OnlineOrder(int id, string productName, int count, int price, int distance)
        : base(id, productName, count, price)
    {
        Distance = distance;
    }

    public int GetDeliveryPrice()
    {
        return (int)Math.Ceiling(Distance / 5.0);
    }

    public string GetOrderDetails()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"Sifariş ID: {Id}");
        sb.AppendLine($"Məhsul: {ProductName}");
        sb.AppendLine($"Sayı: {Count}");
        sb.AppendLine($"Qiymət: {Price} AZN");
        sb.AppendLine($"Ümumi Məbləğ: {GetTotalPrice()} AZN");
        sb.AppendLine($"Məsafə: {Distance} Km");
        sb.AppendLine($"Çatdırılma: {GetDeliveryPrice()} AZN");
        sb.AppendLine($"Ümumi Məbləğ Çatdırılma ilə: {GetTotalPrice() + GetDeliveryPrice()} AZN");

        return sb.ToString();
    }
}
class Program
{
    static void Main()
    {
        Order order1 = new Order(1, "Kitab", 2, 15);

        Console.WriteLine(order1);

        Console.WriteLine();

        order1.IncreaseCount();

        Console.WriteLine(order1);

        Console.WriteLine();

        int diff;
        order1.ChangePrice(20, out diff);

        Console.WriteLine(diff);
        Console.WriteLine(order1.Price);

        Console.WriteLine();

        OnlineOrder onlineOrder = new OnlineOrder(1, "Kitab", 2, 15, 12);

        Console.WriteLine(onlineOrder.GetOrderDetails());
    }
}