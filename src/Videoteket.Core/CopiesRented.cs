namespace Backend;

public class CopiesRented : ICopiesRentedRepository
{
    public int? Id{get;private set;}
    public int RentalOrderId{get;private set;}
    public int RentalCodeId{get;private set;}
    public DateOnly DueDate{get;private set;}
    public DateOnly ActualReturnDate{get;private set;}

    public CopiesRented()
    {
        //Vi lägger till vad jag var på väg att göra här i Infrastructure istället
    }
}