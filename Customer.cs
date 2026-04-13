namespace Lab6;

public class Customer
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public Address DeliveryAddress { get; private set; }

    public Customer(string firstName, string lastName, string email, Address deliveryAddress)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DeliveryAddress = deliveryAddress;
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }
    
    public string GetEmail()
    {
        return $"{Email}";
    }
}