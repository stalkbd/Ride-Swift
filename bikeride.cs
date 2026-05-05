using System;
using RideSwift;
namespace Rideswift;

public class BikeRide : Ride, ITippable
{
    private string _helmetProvided;
    public string HelmetProvided
    {
        get { return _helmetProvided; }
        private set
        {
           
           if (string.IsNullOrWhiteSpace(value))
             throw new InvalidRideDataException("HalmetProvided", value ?? "null");
            _helmetProvided = value;
        }
    }
    public BikeRide(string passengerName, double distanceKm, string helmet)
      : base(passengerName, distanceKm)
    {
        HelmetProvided = helmet;
    }
    public override void AssignDriver()
    {
        //string helmetStatus = ProvidesHelmet ? "Yes" : "No";
        Console.WriteLine("----- Bike Ride ---");
        Console.WriteLine($"[Driver] Bike rider assigned for {PassengerName} | Helmet: {_helmetProvided}");
    }
    public override void CalculateFare()
    {
        //FareAmount = 25 + (DistanceKm * 12);
        SetFareAmount(25 + (DistanceKm * 12));
        Console.WriteLine($"[Invoice] {PassengerName} | Distance: {DistanceKm} | Fare: BDT {FareAmount}");
    }
    public void TipDriver(double amount)
    {
        Console.WriteLine($"[Tip] {PassengerName} tipped bike rider BDT {amount}. Ridesafe!");
    }
}

