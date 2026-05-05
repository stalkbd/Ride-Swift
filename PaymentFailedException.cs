namespace RideSwift
{
public class PaymentFailedException : RideSwiftException
{
public int FailedRideId { get; }
public double Amount { get; }
public string Reason { get; }
public PaymentFailedException(int rideId, double amount, string reason)
: base($"Payment failed for ride #{rideId}: {reason}")
{
FailedRideId = rideId;
Amount = amount;
Reason = reason;
}
public PaymentFailedException(string message, Exception inner): base(message, inner) { }
}
}