using System;
using CityMove.Domain.Models;

namespace CityMove.Domain.Pricing
{
    public class ElectricBikePricingStrategy : IPricingStrategy
    {
        private const decimal UnlockFee = 2.50m;
        private const decimal RatePerMinute = 0.45m;

        public decimal CalculateCost(RideDetails rideDetails)
        {
            if (rideDetails == null)
            {
                throw new ArgumentNullException(nameof(rideDetails));
            }

            return UnlockFee + (rideDetails.DurationMinutes * RatePerMinute);
        }
    }
}