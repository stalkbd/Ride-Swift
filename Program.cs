using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Transactions;
using RideSwift;
namespace Rideswift;

class Programmm
{
    static void Main()
    {
        //   Console.WriteLine("============ RideSwift Booking Desk ============");
        //      Bookingdesk desk = new Bookingdesk();
        //     desk.Bookride("rafiq", 5.2);
        //     desk.Bookride("nadia", 12.0, "Dhanmondi", "Gulshan");
        //     desk.Bookride("tanvir", 8.5, "Banani", "Motijheel", "RIDE50");   
        //  Console.WriteLine("\n");
        //  Ride[] rides = new Ride[]
        // {
        //  new BikeRide("Rafiq", 5.2, true),
        //  new CarRide("Nadia", 12.0, true),
        //  new PremiumRide("Tanvir", 8.5,"Toyota Land Cruiser&quot","8.9")
        // };

        // foreach (Ride r in rides)
        // {
        // r.ProcessTrip();
        // Console.WriteLine();
        // } 
        // Console.WriteLine("========== GPS Live Tracking ==========");
        // Console.WriteLine();
        // foreach (Ride r in rides)
        // {
        // if (r is ITrackable trackable)
        // {
        // trackable.StartTracking();
        // Console.WriteLine(trackable.GetLiveLocation());
        // Console.WriteLine();
        // }
        // }
        // Console.WriteLine("========== Ride Sharing (Fare Split) ==========");
        // Console.WriteLine();
        // foreach (Ride r in rides)
        // {
        // if (r is IShareable shareable)
        // {
        // shareable.AddCoPassenger("Arif");
        // shareable.SplitFare(2);
        // Console.WriteLine();
        // }
        // }
        // Console.WriteLine("========== Driver Tips ==========");
        // Console.WriteLine();
        // foreach (Ride r in rides)
        // {
        // if (r is ITippable tippable)
        // {
        // tippable.TipDriver(50);
        // }
        // }
        // // Console.WriteLine("========== Cancellations & Refunds--for question no 3 ==========");
        // // Console.WriteLine();
        // // foreach (Ride r in rides)
        // // {
        // //     if (r is ICancellable cancel)
        // //     {
        // //         cancel.CancelRide();
        // //         Console.WriteLine($"Refund Issued: BDT {cancel.GetRefundAmount()}");
        // //         Console.WriteLine();
        // //     }
        // // }

        // Console.WriteLine("========== Encapsulation Tests ==========");
        // Console.WriteLine();
        // // Test 1: Empty passenger name
        // try
        // {
        // var bad1 = new BikeRide(" ", 5.0, "Yes");
        // }
        // catch (ArgumentException ex)
        // {
        // Console.WriteLine($"[Rejected] {ex.Message}");
        // }
        // // Test 2: Negative distance
        // try
        // {
        // var bad2 = new CarRide("Nadia", -10, true);
        // }
        // catch (ArgumentException ex)
        // {
        // Console.WriteLine($"[Rejected] {ex.Message}");
        // }
        // // Test 3: Zero distance
        // try
        // {
        // var bad3 = new PremiumRide("Tanvir", 0, " BMW " , "4.8");
        // }
        // catch (ArgumentException ex)
        // {
        // Console.WriteLine($"[Rejected] {ex.Message}");
        // }
        // // Test 4: Invalid helmet value
        // try
        // {
        // var bad4 = new BikeRide("Rafiq", 3.0, "Maybe");
        // }
        // catch (ArgumentException ex)
        // {
        // Console.WriteLine($"[Rejected] {ex.Message}");
        // }

        // Ride r = new BikeRide("Rafiq", 5.2, "Yes");
        // // These should ALL be COMPILE ERRORS:
        // // r.DistanceKm = 100; // CS0200: read-only property
        // // r.FareAmount = 0; // CS0272: protected set
        // // r.RideId = 9999; // CS0200: read-only property
        // // r.BookingTime = ...; // CS0200: read-only property
        // // These should WORK (reading is public):
        // Console.WriteLine($"Ride #{r.RideId}: {r.PassengerName}");
        // Console.WriteLine($" Distance: {r.DistanceKm} km");
        // Console.WriteLine($" Booked at: {r.BookingTime:HH:mm}");

        Console.WriteLine("========== Booking Rides ==========");
        Console.WriteLine();
        List<Ride> booked = new List<Ride>();
        // Ride 1: Valid bike ride
        try
        {
            var r1 = new BikeRide("Rafiq", 5.2, "Yes");
            booked.Add(r1);
            Console.WriteLine($"[BOOKED] Ride #{r1.RideId}: {r1.PassengerName} (Bike,{r1.DistanceKm}km)");
        }
        // catch (ArgumentNullException ex)
        // {
        //     Console.WriteLine($"[REJECTED] Missing field: {ex.ParamName}");
        // }
        // catch (ArgumentOutOfRangeException ex)
        // {
        //     Console.WriteLine($"[REJECTED] Out of range: {ex.ParamName} = {ex.ActualValue}");
        // }
        // catch (ArgumentException ex)
        // {
        //     Console.WriteLine($"[REJECTED] Invalid data: {ex.Message}");
        // }
        catch (InvalidRideDataException ex)
{
Console.WriteLine($"[REJECTED] Field: {ex.FieldName}, Value: {ex.InvalidValue}");
}
catch (RideSwiftException ex)
{
Console.WriteLine($"[PLATFORM ERROR] {ex.Message}");
}
catch (Exception ex)
{
Console.WriteLine($"[SYSTEM ERROR] {ex.Message}");
}
        // Ride 2: INVALID — empty passenger name
        try
        {
            var r2 = new CarRide("", 8.0, true);
            booked.Add(r2);
        }
        // catch (ArgumentNullException ex)
        // {
        //     Console.WriteLine($"[REJECTED] Missing: {ex.ParamName}");
        // }
        // catch (ArgumentException ex)
        // {
        //     Console.WriteLine($"[REJECTED] {ex.Message}");
        // }
        catch (InvalidRideDataException ex)
{
Console.WriteLine($"[REJECTED] Field: {ex.FieldName}, Value: {ex.InvalidValue}");
}
catch (RideSwiftException ex)
{
Console.WriteLine($"[PLATFORM ERROR] {ex.Message}");
}
catch (Exception ex)
{
Console.WriteLine($"[SYSTEM ERROR] {ex.Message}");
}
        // Ride 3: Valid car ride
        try
        {
            var r3 = new CarRide("Nadia", 14.0, true);
            booked.Add(r3);
            Console.WriteLine($"[BOOKED] Ride #{r3.RideId}: {r3.PassengerName} (Car,{r3.DistanceKm}km)");
        }
      
      catch (InvalidRideDataException ex)
{
Console.WriteLine($"[REJECTED] Field: {ex.FieldName}, Value: {ex.InvalidValue}");
}
catch (RideSwiftException ex)
{
Console.WriteLine($"[PLATFORM ERROR] {ex.Message}");
}
catch (Exception ex)
{
Console.WriteLine($"[SYSTEM ERROR] {ex.Message}");
}
        // Ride 4: INVALID — negative distance (GPS glitch)
        try
        {
            var r4 = new PremiumRide("Tanvir", -3.0, "BMW X5", "4.9");
            booked.Add(r4);
        }
        // catch (ArgumentOutOfRangeException ex)
        // {
        //     Console.WriteLine($"[REJECTED] Out of range: {ex.ParamName} = {ex.ActualValue}");
        // }
        // catch (ArgumentException ex)
        // {
        //     Console.WriteLine($"[REJECTED] {ex.Message}");
        // }
        catch (InvalidRideDataException ex)
{
Console.WriteLine($"[REJECTED] Field: {ex.FieldName}, Value: {ex.InvalidValue}");
}
catch (RideSwiftException ex)
{
Console.WriteLine($"[PLATFORM ERROR] {ex.Message}");
}
catch (Exception ex)
{
Console.WriteLine($"[SYSTEM ERROR] {ex.Message}");
}
        // Ride 5: INVALID — bad helmet value
        try
        {
            var r5 = new BikeRide("Sumon", 3.0, "Maybe");
            booked.Add(r5);
        }
        // catch (ArgumentException ex)
        // {
        //     Console.WriteLine($"[REJECTED] {ex.Message}");
        // }
        catch (InvalidRideDataException ex)
{
Console.WriteLine($"[REJECTED] Field: {ex.FieldName}, Value: {ex.InvalidValue}");
}
catch (RideSwiftException ex)
{
Console.WriteLine($"[PLATFORM ERROR] {ex.Message}");
}
catch (Exception ex)
{
Console.WriteLine($"[SYSTEM ERROR] {ex.Message}");
}
        Console.WriteLine($"\nTotal booked: {booked.Count} out of 5 attempted.");
        Console.WriteLine("\n========== Trip Processing ==========");
        Console.WriteLine();
        foreach (Ride r in booked)
        {
            try
            {
                r.ProcessTrip();
            }
            // catch (Exception ex)
            // {
            //     Console.WriteLine($"[ERROR] Failed to process ride #{r.RideId}:{ex.Message}");
            // }
            catch (DriverUnavailableException ex)
{
Console.WriteLine($"[NO DRIVER] {ex.Message}");
Console.WriteLine($" Zone: {ex.Zone} | Wait: {ex.EstimatedWaitMinutes} min");
Console.WriteLine($" Action: Searching nearby zones...");
}
            Console.WriteLine();
        }
        Console.WriteLine("========== GPS Live Tracking ==========");
        Console.WriteLine();


        foreach (Ride r in booked)
        {
            if (r is ITrackable trackable)
            {
                bool started = false;
                try
                {
                    Console.WriteLine($"[GPS] Initiating tracking for ride #{r.RideId}...");
                    started = true;
                    trackable.StartTracking();
                    Console.WriteLine(trackable.GetLiveLocation());
                }
                // catch (InvalidOperationException ex)
                // {
                //     Console.WriteLine($"[GPS FAILED] {ex.Message}");
                // }
                // catch (Exception ex)
                // {
                //     Console.WriteLine($"[GPS ERROR] Unexpected: {ex.Message}");
                // }
                // finally
                // {
                //     if (started)
                //         Console.WriteLine($"[LOG] GPS attempt for ride #{r.RideId}recorded.");
                //     Console.WriteLine();
                // }
                catch (RideSwiftException ex) when (ex.InnerException != null)
{
Console.WriteLine($"[GPS ERROR] {ex.Message}");
Console.WriteLine($" Root cause: {ex.InnerException.Message}");
}
catch (RideSwiftException ex)
{
Console.WriteLine($"[PLATFORM ERROR] {ex.Message}");
}
//                 catch (InvalidRideDataException ex)
// {
// Console.WriteLine($"[REJECTED] Field: {ex.FieldName}, Value: {ex.InvalidValue}");
// }
// catch (RideSwiftException ex)
// {
// Console.WriteLine($"[PLATFORM ERROR] {ex.Message}");
// }
// catch (Exception ex)
// {
// Console.WriteLine($"[SYSTEM ERROR] {ex.Message}");
// }
            }
        }

        Console.WriteLine("========== Ride Sharing (Fare Split) ==========");
        Console.WriteLine();
        foreach (Ride r in booked)
        {
            if (r is IShareable shareable)
            {
                try
                {
                    shareable.AddCoPassenger("Arif");
                    shareable.SplitFare(2);
                }
                // catch (ArgumentOutOfRangeException ex)
                // {
                //     Console.WriteLine($"[SPLIT FAILED] Invalid passengers: {ex.ActualValue}");
                // }
                // catch (InvalidOperationException ex)
                // {
                //     Console.WriteLine($"[SPLIT FAILED] {ex.Message}");
                // }
                catch (PaymentFailedException ex)
{
Console.WriteLine($"[PAYMENT FAILED] {ex.Message}");
Console.WriteLine($" Ride: #{ex.FailedRideId} | Amount: BDT {ex.Amount}");
Console.WriteLine($" Reason: {ex.Reason}");
}
                finally
                {
                    Console.WriteLine($"[LOG] Fare split attempt for ride #{r.RideId}recorded.");
                    Console.WriteLine();
                }
            }
        }

        Console.WriteLine("========== Driver Tips ==========");
        Console.WriteLine();
        foreach (Ride r in booked)
        {
            if (r is ITippable tippable)
            {
                try
                {
                    tippable.TipDriver(50);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"[TIP FAILED] Invalid amount: {ex.ActualValue}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[TIP ERROR] {ex.Message}");
                }
            }
        }
    }
}

