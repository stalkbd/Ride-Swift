using System;
namespace RideSwift
{
    public interface ITrackable
    {
        string GetLiveLocation();
        void StartTracking();
    }
}