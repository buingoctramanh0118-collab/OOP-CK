using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Models.Vehicles;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Infrastructure;

public static class DataSeeder
{
    public static void SeedIfEmpty(ICustomerRepository customers, IShipperRepository shippers, AppConfig cfg)
    {
        if (customers.GetAll().Count == 0)
        {
            customers.Save(new Customer("C001", "Nguyễn Văn An", "0901234567", "an@example.com", CustomerTier.Regular,
                new Address("12 Lê Lợi", "Bến Nghé", "Quận 1", "Hồ Chí Minh")));
            customers.Save(new Customer("C002", "Trần Thị Bình", "0912345678", "binh@example.com", CustomerTier.Vip,
                new Address("45 Trần Phú", "Hải Châu 1", "Hải Châu", "Đà Nẵng")));
        }

        if (shippers.GetAll().Count == 0)
        {
            var hired = new DateTime(2024, 1, 15);
            shippers.Save(new Shipper("S001", "Lê Văn Cường", "0923456789", "cuong@example.com", hired,
                new Motorbike("59X1-123.45", cfg.MotorbikeMaxKg), ShipperStatus.Active, cfg.MaxActiveOrdersPerShipper));
            shippers.Save(new Shipper("S002", "Phạm Văn Dũng", "0934567890", "dung@example.com", hired,
                new Van("51C-678.90", cfg.VanMaxKg), ShipperStatus.Active, cfg.MaxActiveOrdersPerShipper));
            shippers.Save(new Shipper("S003", "Hoàng Thị Em", "0945678901", "em@example.com", hired,
                new Motorbike("59X2-222.22", cfg.MotorbikeMaxKg), ShipperStatus.OffDuty, cfg.MaxActiveOrdersPerShipper));
        }
    }
}
