using System;
using CityMove.Domain.Models;

namespace CityMove.Domain.Pricing
{
    public class StandardBikePricingStrategy : IPricingStrategy
    {
        private const int FreeMinutes = 20;
        private const decimal RatePerMinute = 0.15m;

        public decimal CalculateCost(RideDetails rideDetails)
        {
            if (rideDetails == null)
            {
                throw new ArgumentNullException(nameof(rideDetails));
            }

            int billableMinutes = Math.Max(0, rideDetails.DurationMinutes - FreeMinutes);
            return billableMinutes * RatePerMinute;
        }
    }
}