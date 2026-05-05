namespace RideSwift
{
public class InvalidRideDataException: RideSwiftException
{
public string FieldName{get; set;}
public object InvalidValue{get; set;}
public InvalidRideDataException(): base("Invalid ride data provided.") { }
public InvalidRideDataException(string fieldName, object invalidValue)
: base($"Invalid value for '{fieldName}': '{invalidValue}'")
{
FieldName = fieldName;
InvalidValue = invalidValue;
}
public InvalidRideDataException(string message, Exception inner): base(message, inner) { }
}
}