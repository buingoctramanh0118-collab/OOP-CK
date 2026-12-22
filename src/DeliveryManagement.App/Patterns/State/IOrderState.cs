using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Patterns.State;

public interface IOrderState
{
    OrderStatus Status { get; }

    void Assign(Order order);          
    void Cancel(Order order);        
    void PickUp(Order order);         
    void StartTransit(Order order);    
    void OutForDelivery(Order order); 
    void Complete(Order order);       
    void Fail(Order order);           
    void Redeliver(Order order);      
    void StartReturn(Order order);     
    void FinishReturn(Order order);  
}
