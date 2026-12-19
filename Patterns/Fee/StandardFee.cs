using OOP_CK.Common;

namespace OOP_CK.Patterns.Fee;

public class StandardFee : BaseServiceFee
{
    public StandardFee(AppConfig? config = null) : base(config) { }
    protected override double BaseFeeForFirstKg => Config.StandardBaseFee;
}
