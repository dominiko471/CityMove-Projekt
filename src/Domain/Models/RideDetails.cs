using System;
using CityMove.Domain.Enums;

namespace CityMove.Domain.Models
{
    public class RideDetails
    {
        public VehicleType VehicleType { get; }
        public int DurationMinutes { get; }
        public bool ParkedOutsideZone { get; }

        public RideDetails(VehicleType vehicleType, int durationMinutes, bool parkedOutsideZone = false)
        {
            if (durationMinutes < 0)
            {
                throw new ArgumentException("Duration cannot be negative.", nameof(durationMinutes));
            }

            VehicleType = vehicleType;
            DurationMinutes = durationMinutes;
            ParkedOutsideZone = parkedOutsideZone;
        }
    }
}