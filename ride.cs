
namespace RideSwift
{
public abstract class Ride
{
    private string _passengerName;
    private double _distanceKm;
    public double DistanceKm
    {
        get { return _distanceKm; }
    }
    public double FareAmount { get; protected set; }

    public string PassengerName
    {
        get { return _passengerName; }
        set
        {  
          if (string.IsNullOrWhiteSpace(value))
             throw new InvalidRideDataException("PassengerName", value ?? "null");
        }
    }



    private static int _nextId = 1000; // Auto-increment counter
    public int RideId { get; } // Read-only, set in constructor

    public DateTime BookingTime { get; }
    public Ride(string passengerName, double distanceKm)
    {

        PassengerName = passengerName;

        // if (distanceKm <= 0)
        //     throw new ArgumentOutOfRangeException(nameof(distanceKm), distanceKm, "Distance must be greater than zero.");
        // actual value that was wrong    
        if (distanceKm <= 0)
             throw new InvalidRideDataException("DistanceKm", distanceKm); 
        _distanceKm = distanceKm;
        FareAmount = 0;
        RideId = _nextId++; // Auto-assigns 1000, 1001, 1002...
        BookingTime = DateTime.Now;
    }
    public abstract void AssignDriver();
    public abstract void CalculateFare();
    protected void SetFareAmount(double amount)
    {
      if (amount < 0)
            throw new InvalidRideDataException("FareAmount", amount);  
        FareAmount = amount;
    }

    public string PickupLocation { get; }

    public Ride(string passengerName, double distanceKm, string pickupLocation = "Current Location")
    {
        if (string.IsNullOrWhiteSpace(pickupLocation))
        {
            throw new ArgumentException("Pickup location cannot be empty.");
        }
        PickupLocation = pickupLocation;
    }

    public void ProcessTrip()
    {
        AssignDriver();
        CalculateFare();
        Console.WriteLine($"[Invoice] Ride #{RideId} | {PassengerName}");
        Console.WriteLine($" Distance: {DistanceKm} km | Fare: BDT {FareAmount}");
        Console.WriteLine($"Booked: {BookingTime:yyyy-MM-dd HH:mm}");
    }
}
}

