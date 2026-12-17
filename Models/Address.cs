
namespace OOP_CK.Models;
    public class Address
    {
        public string AddressId { get; set; }
        public string Street { get; set; }
        public string Ward { get; set; }
        public string District { get; set; }
        public string Province { get; set; }

        public Address(
            string addressId,
            string street,
            string ward,
            string district,
            string province)
        {
            AddressId = addressId;
            Street = street;
            Ward = ward;
            District = district;
            Province = province;
        }

        public string GetFullAddress()
        {
            return $"{Street}, {Ward}, {District}, {Province}";
        }
    }