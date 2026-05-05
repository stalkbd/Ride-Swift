using RideSwift;
namespace RideSwift;

public class CarRide : Ride, ITrackable, IShareable, ITippable, ICancellable
{
    public bool IsAC { get; set; }
    public CarRide(string passengerName, double distanceKm, bool isAC)
        : base(passengerName, distanceKm)
    {
        IsAC = isAC;
    }
    public override void AssignDriver()
    {
        Console.WriteLine("--- Car Ride ---");
        if (IsAC)
            Console.WriteLine($"[Driver] Sedan (AC) assigned for {PassengerName}");
        else
            Console.WriteLine($"[Driver] Sedan (Non-AC) assigned for {PassengerName}");
    // Simulate driver availability check
            if (new Random().Next(0, 4) == 0) // 1 in 4 chance
             throw new DriverUnavailableException("Mirpur", 12);
              Console.WriteLine($"[Driver] Car driver assigned for {PassengerName}");
    }
    public override void CalculateFare()
    {
        if (IsAC)
        {
            FareAmount = 50 + (DistanceKm * 18);
            Console.WriteLine($"[Fare Calc] Car fare (AC): BDT 50 + (18.0 x {DistanceKm})");
        }
        else
        {
            FareAmount = 40 + (DistanceKm * 14);
            Console.WriteLine($"[Fare Calc] Car fare (Non-AC): BDT 40 + (14.0 x {DistanceKm})");
        }
    }
    public string GetLiveLocation()
    {
        return $"Car with {PassengerName} is currently on Mirpur Road, Dhaka";
    }
    // public void StartTracking()
    // {
    // Console.WriteLine($"[GPS] Live tracking started for {PassengerName}'s car ride");
    // }
    // public void StartTracking()
    // {
    //     if (FareAmount <= 0)
    //         throw new InvalidOperationException($"Cannot start tracking for {PassengerName}: ride not yet booked.");
    //     Console.WriteLine($"[GPS] Live tracking started for {PassengerName}'s car ride");
    // }
public void StartTracking()
{
try
{
// Simulate third-party GPS API call
if (new Random().Next(0, 4) == 0)
throw new Exception("GPS API: Connection refused");
Console.WriteLine($"[GPS] Live tracking started for {PassengerName}");
}
catch (Exception ex)
{
throw new RideSwiftException(
$"GPS tracking failed for ride #{RideId}", ex);
}
}




    public void AddCoPassenger(string name)
    {
        Console.WriteLine($"[Pool] {name} added as co-passenger with {PassengerName}");
    }

    //post lab excercise ----question no 5

    public double SplitFare(int totalPassengers)
    {
        if (totalPassengers <= 0)
          throw new InvalidRideDataException("totalPassengers", totalPassengers);
if (FareAmount <= 0)
throw new PaymentFailedException(RideId, 0, "Fare not yet calculated");

if (new Random().Next(0, 5) == 0)
throw new PaymentFailedException(RideId, FareAmount, "Payment gatewaytimeout");
double split = FareAmount / totalPassengers;
Console.WriteLine($"[Split] BDT {FareAmount} / {totalPassengers} = BDT{split:F1}/person");
return split;
}
    


    // --- ITippable ---
    public void TipDriver(double amount)
    {
        Console.WriteLine($"[Tip] {PassengerName} tipped car driver BDT {amount}. Thankyou!");
    }
    //----------------for question no 3-----------------------
    public bool CancelRide()
    {
        Console.WriteLine($"[Cancel] {PassengerName} cancelled their CarRide ride.");
        return true;
    }
    public double GetRefundAmount()
    {
        return FareAmount * 0.50;
    }

}

