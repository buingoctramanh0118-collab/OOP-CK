
namespace OOP_CK.Models;
public class Parcel
{
    public string ParcelId { get; set; }
    public string Description { get; set; }
    public double Weight { get; set; }
    public decimal DeclaredValue { get; set; }
    public bool IsFragile { get; set; }

    public Parcel(
        string parcelId,
        string description,
        double weight,
        decimal declaredValue,
        bool isFragile)
    {
        if (string.IsNullOrWhiteSpace(parcelId))
            throw new ArgumentException("Parcel ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Parcel description cannot be empty.");

        if (weight <= 0 || weight > 50)
            throw new ArgumentException("Parcel weight must be greater than 0 and at most 50 kg.");

        if (declaredValue < 0)
            throw new ArgumentException("Declared value cannot be negative.");

        ParcelId = parcelId;
        Description = description;
        Weight = weight;
        DeclaredValue = declaredValue;
        IsFragile = isFragile;
    }
}
