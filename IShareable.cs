using System;
namespace RideSwift;

public interface IShareable
{
    void AddCoPassenger(string name);
    double SplitFare(int totalPassengers);
}
