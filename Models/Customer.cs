
namespace OOP_CK.Models;
public class Customer
{
    public string CustomerId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public bool IsVip { get; set; }

    public Customer(
        string customerId,
        string fullName,
        string phoneNumber)
    {
        CustomerId = customerId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
        IsVip = false;
    }
}
