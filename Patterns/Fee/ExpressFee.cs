using OOP_CK.Common;

namespace OOP_CK.Patterns.Fee;

public class ExpressFee : BaseServiceFee
{
    public ExpressFee(AppConfig? config = null) : base(config) { }
    protected override double BaseFeeForFirstKg => Config.ExpressBaseFee;
}
