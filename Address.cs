namespace Lab6;

public class Address
{
    public string City { get; private set; }
    public string Street { get; private set; }
    public string PostalCode { get; private set; }

    public Address(string city, string street, string postalCode)
    {
        City = city;
        Street = street;
        PostalCode = postalCode;
    }

    public string GetFullAddress()
    {
        return $"{City}, {Street}, {PostalCode}";
    }
}