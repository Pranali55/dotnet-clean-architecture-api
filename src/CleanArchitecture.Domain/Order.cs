namespace CleanArchitecture.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public decimal TotalAmount { get; private set; }

    public void Calculate(decimal price, int quantity)
    {
        TotalAmount = price * quantity;
    }
}