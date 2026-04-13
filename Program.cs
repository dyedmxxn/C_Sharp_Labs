using System;

namespace Lab6
{
    class Program
    {
        static void Main(string[] args)
        {
            Address deliveryAddress = new Address("Kyiv", "Shevchenka St., 15", "01032");
            
            Customer customer = new Customer("Oleksandr", "Petrenko", "o.petrenko@example.com", deliveryAddress);
            
            Order order = new Order("ORDER-77492", DateTime.Now, customer);
            
            Product product1 = new Product("Mechanical Keyboard", 125.50m, "Peripherals");
            Product product2 = new Product("Wireless Mouse", 55.00m, "Peripherals");
            Product product3 = new Product("USB-C Hub", 35.99m, "Accessories");
            
            order.AddProduct(product1);
            order.AddProduct(product2);
            order.AddProduct(product3);
            
            order.PrintReceipt();
        }
    }
}