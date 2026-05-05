namespace RideSwift
{
public class DriverUnavailableException : RideSwiftException
{
public string Zone { get; }
public int EstimatedWaitMinutes { get; }
public DriverUnavailableException(string zone, int waitMinutes): base($"No drivers available in {zone}. Est. wait: {waitMinutes} min")
{
Zone = zone;
EstimatedWaitMinutes = waitMinutes;
}
public DriverUnavailableException(string message, Exception inner): base(message, inner) { }
}
}