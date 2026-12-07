using System;
using CityMove.Domain.Models;
using CityMove.Domain.Pricing;

namespace CityMove.Domain.Services
{
    public class RentalCostCalculator
    {
        private IPricingStrategy _pricingStrategy;

        public RentalCostCalculator(IPricingStrategy pricingStrategy)
        {
            _pricingStrategy = pricingStrategy ?? throw new ArgumentNullException(nameof(pricingStrategy));
        }

        public void SetStrategy(IPricingStrategy pricingStrategy)
        {
            _pricingStrategy = pricingStrategy ?? throw new ArgumentNullException(nameof(pricingStrategy));
        }

        public decimal CalculateFinalCost(RideDetails rideDetails)
        {
            if (rideDetails == null)
            {
                throw new ArgumentNullException(nameof(rideDetails));
            }

            return _pricingStrategy.CalculateCost(rideDetails);
        }
    }
}