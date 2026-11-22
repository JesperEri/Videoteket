namespace Backend;

public interface IRentalOrderRepository
{
    public void CreateRentalOrder();

    public void AddPhysicalCopyToOrder();

    public DateOnly ReturnDueDate();
}