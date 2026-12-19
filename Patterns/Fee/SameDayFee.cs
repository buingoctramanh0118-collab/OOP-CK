using OOP_CK.Common;

namespace OOP_CK.Patterns.Fee;

public class SameDayFee : BaseServiceFee
{
    public SameDayFee(AppConfig? config = null) : base(config) { }
    protected override double BaseFeeForFirstKg => Config.SameDayBaseFee;
}
