# DeliveryManagement – Quản lý giao hàng (C# / .NET 8)

Bài tập OOP: mô phỏng vòng đời một đơn giao hàng (khách tạo đơn → điều phối phân công → shipper lấy/giao → thu COD, đối soát).
10 use case (A1–A5 của thành viên A, B1–B5 của thành viên B), 12 quy tắc nghiệp vụ BR1–BR12, 5 mẫu thiết kế.

## Chạy

```bash
cd src/DeliveryManagement.App
dotnet run                # lưu dữ liệu vào thư mục Data/*.csv
dotnet run -- --memory    # chạy thử, dữ liệu chỉ trong bộ nhớ
```

Dữ liệu mẫu tự nạp lần đầu: khách `C001` (thường), `C002` (VIP); shipper `S001` (xe máy), `S002` (xe tải), `S003` (đang nghỉ).
Luồng thử nhanh: Khách C001 tạo đơn → Điều phối phân công cho S002 → Shipper S002 lấy hàng / vận chuyển / đi giao / giao thành công → Khách xem hành trình → Điều phối đối soát COD.

## Test

```bash
dotnet test            # từ thư mục gốc (xUnit, cần tải gói NuGet lần đầu)
```

Bộ test phủ BR1–BR12, cả 10 use case (luồng chính và luồng thay thế), máy trạng thái, observer và lưu/nạp CSV.

## Đóng gói

```bash
dotnet publish src/DeliveryManagement.App -c Release -o publish
# chạy: publish/DeliveryManagement (cần có appsettings.json cạnh file chạy)
```

## Cấu trúc (bốn tầng: Ui → Service → Repository → Model)

```
src/DeliveryManagement.App
├─ Enums/            CustomerTier, FailureReason, OrderStatus, PaymentMethod, PaymentStatus, ServiceType, ShipperStatus
├─ Models/           Entity: Person, Customer, Employee, Shipper, Dispatcher, Address, Parcel, Order,
│                    DeliveryTask, DeliveryAttempt, TrackingEvent, Payment, Invoice
│  └─ Vehicles/      Vehicle (abstract), Motorbike, Van
├─ Patterns/
│  ├─ Strategy/      IFeeCalculator, WeightBasedFee, StandardFee, ExpressFee, SameDayFee
│  ├─ Decorator/     FeeDecorator, CodSurcharge, InsuranceSurcharge, VipDiscount
│  ├─ State/         IOrderState, BaseOrderState, 10 lớp trạng thái, OrderStateFactory
│  └─ Observer/      IOrderObserver, TrackingLogger, BillingListener, ShipperLoadListener
├─ Repositories/     IRepository<T,TId> + interface từng thực thể; InMemory/ (test) và Csv/ (chạy thật)
├─ Services/         OrderService, FeeService, TrackingService, BillingService,
│                    DispatchService, DeliveryService, ReportService, OrderStatusPublisher
├─ UI/               CustomerConsole, DispatcherConsole, ShipperConsole (Boundary)
├─ Infrastructure/   AppConfig, Validator, IdGenerator, DataSeeder, 4 exception
├─ appsettings.json  Mọi ngưỡng/tỷ lệ nghiệp vụ (đổi số không cần biên dịch lại)
└─ Program.cs        Composition root: nơi duy nhất chọn Csv/InMemory và nối các phần
tests/DeliveryManagement.Tests   xUnit
```

## Use case → hàm điều khiển

| UC | Hàm | BR |
|---|---|---|
| A1 Tạo đơn | `OrderService.CreateOrder` | BR1, BR4, BR12 |
| A2 Tính phí | `FeeService.CalculateFee`, `OrderService.Quote` | BR2, BR3, BR4, BR11 |
| A3 Hủy đơn | `OrderService.CancelOrder` | BR5 |
| A4 Theo dõi | `TrackingService.GetTimeline` | – |
| A5 Thanh toán/hóa đơn | `BillingService.Pay / CollectCod / IssueInvoice / Settle` | BR3, BR9 |
| B1 Phân công | `DispatchService.Assign` | BR7 |
| B2 Lấy hàng | `DeliveryService.PickUp` | BR6 |
| B3 Giao thành công | `DeliveryService.CompleteDelivery` | BR6, BR10 |
| B4 Giao thất bại | `DeliveryService.ReportFailure` | BR6, BR8, BR9 |
| B5 Thống kê | `ReportService.Summary / ShipperIncome / SuccessRate` | BR10 |

## Quy tắc → nơi cài

| BR | Nơi cài |
|---|---|
| BR1 cân nặng (0, 50] kg | `Parcel` (constructor) |
| BR2 cước nền + bậc khối lượng + vùng ×1,5 | `StandardFee / ExpressFee / SameDayFee` (Strategy) |
| BR3 COD 1%, tối thiểu 5.000 đ | `CodSurcharge` |
| BR4 khai báo > 5 triệu: bảo hiểm 0,5% | `InsuranceSurcharge`, `Parcel.NeedsInsurance` |
| BR5 chỉ hủy khi CREATED/ASSIGNED | `CreatedState.Cancel`, `AssignedState.Cancel` |
| BR6 không nhảy cóc trạng thái | `BaseOrderState` + các lớp trạng thái |
| BR7 tải ≤ tải xe và ≤ 15 đơn | `Shipper.CanTake / EnsureCanTake`, `Vehicle.CanCarry` |
| BR8 tối đa 3 lần giao, thất bại phải có lý do | `DeliveryTask.AddAttempt`, `DeliveryAttempt` |
| BR9 phí hoàn = 50% cước | `FeeService.ReturnFee` |
| BR10 hoa hồng 70% | `ReportService.Commission` |
| BR11 VIP giảm 10% | `VipDiscount` (bọc ngoài cùng) |
| BR12 SĐT 10 số bắt đầu bằng 0; địa chỉ không rỗng | `Validator.ValidatePhone`, `Address` |

## Các giả định (tự đặt, đổi trong `appsettings.json`)

- Giá nền: Standard 15.000, Express 25.000, SameDay 40.000 đ. Bậc khối lượng: ≤2 kg +0; ≤5 kg +5.000; ≤10 kg +12.000; ≤20 kg +25.000; ≤50 kg +50.000.
- VAT hóa đơn 10%, cộng trên cước; khoản trả trước = cước + VAT.
- Tỷ lệ giao thành công = Delivered / (Delivered + Returned) trong khoảng ngày. Tổng cước trong thống kê không tính đơn hủy.
- Đơn có 10 trạng thái (tài liệu ghi "8"): thêm các trạng thái cuối Delivered/Returned/Cancelled thành lớp riêng cho rõ ràng.
- Để máy trạng thái đi tới `InTransit` / `OutForDelivery` và giao lại được, `DeliveryService` có thêm `StartTransit`, `StartOutForDelivery`, `Redeliver`.
- Shipper và Customer được "đăng nhập" bằng cách nhập mã; không có mật khẩu.
- Khách chỉ hủy, xem hành trình, thanh toán, xem hóa đơn được đơn của chính mình; đơn của người khác báo "không tìm thấy" để không lộ thông tin. Giao diện không in danh sách khách hàng.
- Nhập sai một ô (cân nặng, SĐT, địa chỉ...) thì chỉ hỏi lại ô đó.
