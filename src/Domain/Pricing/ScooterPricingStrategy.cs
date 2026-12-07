using System;
using CityMove.Domain.Models;

namespace CityMove.Domain.Pricing
{
    public class ScooterPricingStrategy : IPricingStrategy
    {
        private const decimal UnlockFee = 3.00m;
        private const decimal RatePerMinute = 0.60m;
        private const decimal OutOfZonePenalty = 50.00m;

        public decimal CalculateCost(RideDetails rideDetails)
        {
            if (rideDetails == null)
            {
                throw new ArgumentNullException(nameof(rideDetails));
            }

            decimal total = UnlockFee + (rideDetails.DurationMinutes * RatePerMinute);

            if (rideDetails.ParkedOutsideZone)
            {
                total += OutOfZonePenalty;
            }

            return total;
        }
    }
}