using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Services;

namespace DeliveryManagement.App.UI;

public sealed class DispatcherConsole
{
    private readonly DispatchService _dispatch;
    private readonly ReportService _report;
    private readonly BillingService _billing;
    private readonly ConsoleIo _io;

    public DispatcherConsole(DispatchService dispatch, ReportService report, BillingService billing, ConsoleIo io)
    {
        _dispatch = dispatch;
        _report = report;
        _billing = billing;
        _io = io;
    }

    public void Run()
    {
        while (true)
        {
            var choice = _io.Menu("ĐIỀU PHỐI VIÊN",
                "Đơn chờ phân công", "Danh sách shipper", "Phân công đơn (B1)", "Thống kê (B5)", "Đối soát tiền COD");
            switch (choice)
            {
                case null or 0: return;
                case 1: _io.Try(ShowPending); break;
                case 2: _io.Try(ShowShippers); break;
                case 3: _io.Try(Assign); break;
                case 4: _io.Try(Report); break;
                case 5: _io.Try(Settle); break;
                default: _io.Line("Lựa chọn không hợp lệ."); break;
            }
        }
    }

    private void ShowPending()
    {
        foreach (var o in _dispatch.GetPendingOrders())
        {
            _io.Line($"{o.Id}  {o.Parcel.WeightKg} kg  → {o.DeliveryAddress.Province,-14} {o.ReceiverName}");
        }
    }

    private void ShowShippers()
    {
        foreach (var s in _dispatch.GetShippers())
        {
            _io.Line($"{s.Id}  {s.Name,-18} {s.Vehicle.TypeName,-9} {s.Status,-8} " +
                     $"{s.ActiveCount}/{s.MaxActiveOrders} đơn, {s.CurrentLoadKg}/{s.Vehicle.MaxLoadKg} kg");
        }
    }

    private void Assign()
    {
        var task = _dispatch.Assign(_io.AskText("Mã đơn"), _io.AskText("Mã shipper"));
        _io.Line($"Đã phân công. Mã nhiệm vụ: {task.Id}.");
    }

    private void Report()
    {
        var from = _io.AskDate("Từ ngày");
        var to = _io.AskDate("Đến ngày");
        var s = _report.Summary(from, to);
        _io.Line($"Tổng số đơn: {s.TotalOrders}");
        foreach (var kv in s.CountByStatus.Where(k => k.Value > 0))
        {
            _io.Line($"  {Fmt.Status(kv.Key),-18} {kv.Value}");
        }

        _io.Line($"Tổng cước (không tính đơn hủy): {Fmt.Money(s.TotalFee)}");
        _io.Line($"Tỷ lệ giao thành công: {s.SuccessRate:P1}");
        _io.Line("Thu nhập shipper:");
        foreach (var sh in _dispatch.GetShippers())
        {
            _io.Line($"  {sh.Id} {sh.Name,-18} {Fmt.Money(_report.ShipperIncome(sh.Id, from, to))}");
        }
    }

    private void Settle()
    {
        var pending = _billing.GetPendingSettlements();
        if (pending.Count == 0)
        {
            _io.Line("Không có khoản nào chờ đối soát.");
            return;
        }

        foreach (var p in pending)
        {
            _io.Line($"{p.Id}  đơn {p.OrderId}  {Fmt.Money(p.Amount)}");
        }

        var p2 = _billing.Settle(_io.AskText("Mã khoản cần đối soát"));
        _io.Line($"Đã đối soát {p2.Id}.");
    }
}
