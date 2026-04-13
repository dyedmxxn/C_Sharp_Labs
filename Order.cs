using System.Text;

namespace Lab6;

public class Order
{
    public string OrderNumber { get; private set; }
    public DateTime OrderDate { get; private set; }
    public Customer OrderCustomer { get; private set; }
    
    private List<Product> _products = new List<Product>();

    public Order(string orderNumber, DateTime orderDate, Customer customer)
    {
        OrderNumber = orderNumber;
        OrderDate = orderDate;
        OrderCustomer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal CalculateTotal()
    {
        decimal sum = 0;
        for (int i = 0; i < _products.Count; i++)
        {
            sum += _products[i].Price;
        }
        return Math.Round(sum, 2);
    }

    public void PrintReceipt()
    {
        StringBuilder items = new StringBuilder();
        for (int i = 0; i < _products.Count; i++)
        {
            if (i != _products.Count - 1)
            {
                items.AppendLine($"{i + 1}. {_products[i].Name} -  {_products[i].Price}$");
            }
            else
            {
                items.Append($"{i + 1}. {_products[i].Name} -  {_products[i].Price}$");
            }
        }
        
        string receipt = $"""
                         ========= ORDER RECEIPT =========
                         Order number: {OrderNumber}
                         Order date: {OrderDate}
                         Customer:  {OrderCustomer.GetFullName()}
                         Delivery address: {OrderCustomer.DeliveryAddress.GetFullAddress()}
                         ---------------------------------
                         Items for purchase: 
                         {items.ToString()}
                         ---------------------------------
                         Total: {CalculateTotal()}$
                         Thank you for your purchase! A copy of this receipt will be sent to {OrderCustomer.GetEmail()}
                         """;
        
        Console.WriteLine(receipt);
    }
}