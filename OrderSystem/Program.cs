using System.Globalization;
using OrderSystem.entities;
using OrderSystem.entities.enums;

namespace OrderSystem
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Enter client data: ");

            Console.WriteLine("Name: ");
            string clientName = Console.ReadLine();
            Console.WriteLine("Email:");
            string clientEmail = Console.ReadLine();
            Console.WriteLine("Birth date (dd/mm/yyyy): ");
            string dateString = Console.ReadLine();
            DateTime clientBirthDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", new CultureInfo("pt-BR"));

            Client clientOne = new Client(clientName, clientEmail, clientBirthDate);

            Console.WriteLine("Enter order data: ");

            Console.WriteLine("Status (PENDING_PAYMENT, PROCESSING, SHIPPED, DELIVERED): ");
            string statusString = Console.ReadLine();
            OrderStatus status = Enum.Parse<OrderStatus>(statusString);
            Console.WriteLine("How many items to this order? ");
            int numberOfItens = int.Parse(Console.ReadLine());

            Order orderOne = new Order(status, clientOne);

            for (int i = 1; i <= numberOfItens; i++)
            {
                Console.WriteLine($"Enter #{i} item data: ");
                Console.WriteLine("Product name: ");
                string productName = Console.ReadLine();
                Console.WriteLine("Product price: ");
                decimal productPrice = decimal.Parse(Console.ReadLine());
                Console.WriteLine("Quantity: ");
                int quantity = int.Parse(Console.ReadLine());

                Product product = new Product(productName, productPrice);
                OrderItem orderItem = new OrderItem(quantity, product);
                orderOne.AddItem(orderItem);
            }

            Console.WriteLine(orderOne.ToString());
        }
    }
}