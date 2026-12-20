using OOP_CK.Enums;
using OOP_CK.Models;

namespace OOP_CK.Patterns.Observer;

public sealed record OrderStatusChanged(
    Order Order,
    OrderStatus From,
    OrderStatus To,
    string Note);
