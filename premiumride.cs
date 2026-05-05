using Rideswift;
using RideSwift;

namespace Rideswift;

public class PremiumRide : Ride, ITrackable, IShareable, ITippable, ICancellable
{
    private string _vehicleModel;
    public string VehicleModel
    {
        get { return _vehicleModel; }
        private set
        {
            // if (value == null)
            //     throw new ArgumentNullException(nameof(VehicleModel));
            // if (string.IsNullOrWhiteSpace(value))
            //     throw new ArgumentException(
            //     "Vehicle model cannot be empty.", nameof(VehicleModel));

            if (string.IsNullOrWhiteSpace(value))
throw new InvalidRideDataException("VehicleModel", value ?? "null");
            _vehicleModel = value;
        }
    }
    private string _driverRating;
    public string DriverRating
    {
        get { return _driverRating; }
        private set
        {
            // if (value == null)
            //     throw new ArgumentNullException(nameof(DriverRating));
            // if (string.IsNullOrWhiteSpace(value))
            //     throw new ArgumentException("Driver ratting  cannot be empty.", nameof(DriverRating));
            if (string.IsNullOrWhiteSpace(value))
            throw new InvalidRideDataException("DriverRating", value ?? "null");
            _driverRating = value;
        }
    }
       public PremiumRide(string passengerName, double distanceKm, string vehiclemodel, string rating)
        : base(passengerName, distanceKm)
    {
        VehicleModel = vehiclemodel;
        DriverRating = rating;
    }
    // public override void AssignDriver()
    // {
    //     Console.WriteLine("--- Premium Ride ---");
    //     Console.WriteLine($"[Driver] {VehicleModel} assigned for {PassengerName} | Driver rating: {DriverRating}");
    // }
    public override void AssignDriver()
{
// Simulate driver availability check
if (new Random().Next(0, 4) == 0) // 1 in 4 chance
throw new DriverUnavailableException("Mirpur", 12);
Console.WriteLine($"[Driver] Car driver assigned for {PassengerName}");
}
    public override void CalculateFare()
    {
        SetFareAmount(150 + (DistanceKm * 35));
        Console.WriteLine($"[Fare Calc] Premium fare: BDT 150 + (35.0 x {DistanceKm})");
    }
    public string GetLiveLocation()
    {
        return $"Premium vehicle {VehicleModel} near Banani, Dhaka | ETA: 2 min";
    }
    // public void StartTracking()
    // {
    // Console.WriteLine($"[GPS] Live tracking started for {PassengerName}'s Premium ride");
    // }
    // public void StartTracking()
    // {
    //     if (FareAmount <= 0)
    //         throw new InvalidOperationException(
    //         $"Cannot start tracking for {PassengerName}: ride not yet booked.");
    //     Console.WriteLine($"[GPS] Live tracking started for {PassengerName}'s premium ride");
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
    // public double SplitFare(int totalPassengers)
    // {
    //     if (totalPassengers <= 0)
    //         throw new ArgumentOutOfRangeException(
    //         nameof(totalPassengers), totalPassengers,
    //         "Total passengers must be at least 1.");
    //     if (FareAmount <= 0)
    //         throw new InvalidOperationException($"Cannot split fare for {PassengerName}: fare has not been calculatedyet.");
    //     double split = FareAmount / totalPassengers;
    //     Console.WriteLine($"[Split] Fare BDT {FareAmount} split {totalPassengers} ways =BDT {split:F1}/person");
    //     return split;
    // }
    public double SplitFare(int totalPassengers)
{
     if (totalPassengers <= 0)
   
    throw new InvalidRideDataException("totalPassengers", totalPassengers);
if (FareAmount <= 0)
throw new PaymentFailedException(RideId, 0, "Fare not yet calculated");
// Simulate gateway failure
if (new Random().Next(0, 5) == 0)
throw new PaymentFailedException(RideId, FareAmount, "Payment gatewaytimeout");
double split = FareAmount / totalPassengers;
Console.WriteLine($"[Split] BDT {FareAmount} / {totalPassengers} = BDT{split:F1}/person");
return split;
}
 public void TipDriver(double amount)
    {
        Console.WriteLine($"[Tip] {PassengerName} tipped premium ride driver BDT {amount}.  5-star service!");
    }

    //----------------for question no 3-----------------------
    public bool CancelRide()
    {
        Console.WriteLine($"[Cancel] {PassengerName} cancelled their Premium ride.");
        return true;
    }
    public double GetRefundAmount()
    {
        return FareAmount * 0.50;
    }

}