namespace RideSwift;

public class RideSwiftException : Exception
{
public RideSwiftException(): base("A RideSwift platform error occurred.") { }
public RideSwiftException(string message): base(message) { }
public RideSwiftException(string message, Exception innerException): base(message, innerException) { }
}
