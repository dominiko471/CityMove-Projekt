using CityMove.Domain.Models;

namespace CityMove.Domain.Pricing
{
    public interface IPricingStrategy
    {
        decimal CalculateCost(RideDetails rideDetails);
    }
}