using DeliveryManagement.App.UI;
using Xunit;

namespace DeliveryManagement.Tests;

public class UiTests
{
    private static string RunCustomer(TestApp app, string input)
    {
        var output = new StringWriter();
        var io = new ConsoleIo(new StringReader(input), output);
        new CustomerConsole(app.OrderService, app.TrackingService, app.Billing, io).Run();
        return output.ToString();
    }

    [Fact]
    public void WrongWeight_AsksAgain_KeepsOtherAnswers_AndCreatesOrder()
    {
        var app = new TestApp();
        var input = string.Join("\n", "C001", "1", "Nguyễn Nhận", "0987654321",
            "1 A", "P", "Q", "HCM", "2 B", "P", "Q", "HN",
            "abc", "0", "60", "2", "100000", "1", "0", "0") + "\n";
        var text = RunCustomer(app, input);

        Assert.Equal(3, text.Split("Vui lòng nhập lại").Length - 1);
        Assert.Single(app.Orders.GetAll());
        Assert.Equal(2m, app.Orders.GetAll()[0].Parcel.WeightKg);
    }

    [Fact]
    public void BadPhone_AsksAgain()
    {
        var app = new TestApp();
        var input = string.Join("\n", "C001", "1", "Nhận", "123", "0987654321",
            "1 A", "P", "Q", "HCM", "2 B", "P", "Q", "HN", "3", "0", "1", "0", "0") + "\n";
        var text = RunCustomer(app, input);
        Assert.True(text.Contains("SĐT người nhận không hợp lệ"));
        Assert.Single(app.Orders.GetAll());
    }

    [Fact]
    public void CustomerConsole_NeverPrintsOtherCustomersData()
    {
        var app = new TestApp();
        var text = RunCustomer(app, "C001\n0\n");
        Assert.False(text.Contains("0912345678"));      
        Assert.False(text.Contains("Trần Thị Bình"));   
    }

    [Fact]
    public void EndOfInput_DoesNotLoopForever()
    {
        var app = new TestApp();
        RunCustomer(app, "C001\n1\nNhận\n0987654321\n1\nP\nQ\nT\n2\nP\nQ\nT\nabc\n");
        Assert.Empty(app.Orders.GetAll());
    }
}
