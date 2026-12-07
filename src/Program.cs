using System;
using CityMove.Domain.Enums;
using CityMove.Domain.Models;
using CityMove.Domain.Pricing;
using CityMove.Domain.Services;

namespace CityMove.Demo
{
    internal class Program
    {
        private static void Main()
        {
            var standardBikeRide = new RideDetails(VehicleType.StandardBike, durationMinutes: 35);
            var calculator = new RentalCostCalculator(new StandardBikePricingStrategy());
            Console.WriteLine($"Rower tradycyjny (35 min): {calculator.CalculateFinalCost(standardBikeRide):F2} PLN");

            var electricBikeRide = new RideDetails(VehicleType.ElectricBike, durationMinutes: 15);
            calculator.SetStrategy(new ElectricBikePricingStrategy());
            Console.WriteLine($"Rower elektryczny (15 min): {calculator.CalculateFinalCost(electricBikeRide):F2} PLN");

            var scooterRide = new RideDetails(VehicleType.Scooter, durationMinutes: 10, parkedOutsideZone: true);
            calculator.SetStrategy(new ScooterPricingStrategy());
            Console.WriteLine($"Hulajnoga (10 min, poza strefa): {calculator.CalculateFinalCost(scooterRide):F2} PLN");
        }
    }
}