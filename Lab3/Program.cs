using System;

namespace Lab3
{
    class Program
    {
        static void Main(string[] args)
        {
            int distance = IntInput("Enter travel distance(km): ");
            float avgGasUsage = FloatInput("Enter average gas usage(n.nL per 100 km): ");
            float gasPrice =  FloatInput("Enter gas price(n$ per one liter): ");
            int avgSpeed = IntInput("Enter average speed(km/h): ");

            float fuelNeeded = CalculateFuelNeeded(distance, avgGasUsage);
            float travelCost = CalculateTravelCost(gasPrice, fuelNeeded);
            float travelTime = CalculateTravelTime(distance, avgSpeed);
            int travelTimeHours = GetHours(travelTime);
            int travelTimeMinutes = GetMinutes(travelTime);
            int stops = CalculateStops(travelTime);
            float distanceMiles = ConvertToMiles(distance);
            PrintTripSummary(distance, distanceMiles, travelTimeHours, travelTimeMinutes, stops, fuelNeeded, travelCost);
        }

        private static int IntInput(string text)
        {
            int result;
            do
            {
                Console.Write($"{text}");
            } while(!int.TryParse(Console.ReadLine(), out result));

            return result;
        }
        
        private static float FloatInput(string text)
        {
            float result;
            do
            {
                Console.Write($"{text}");
            } while(!float.TryParse(Console.ReadLine(), out result));

            return result;
        }

        private static float CalculateFuelNeeded(int distance, float avgGasUsage)
        {
            float avgPerKm = avgGasUsage / 100;
            return MathF.Round(avgPerKm * distance, 1);
        }

        private static float CalculateTravelCost(float gasPrice, float fuelNeeded)
        {
            return MathF.Round(fuelNeeded * gasPrice, 2);
        }

        private static float CalculateTravelTime(int distance, int avgSpeed)
        {
            return MathF.Round(distance / (float) avgSpeed, 2);
        }

        private static int GetHours(float travelTime)
        {
            return (int) travelTime;
        }
        
        private static int GetMinutes(float travelTime)
        {
            int travelTimeHours = (int) travelTime;
            return (int) MathF.Round((travelTime - travelTimeHours) * 60);
        }

        private static int CalculateStops(float travelTime)
        {
            return (int)(travelTime / 2.5f);
        }

        private static float ConvertToMiles(int distance)
        {
            return MathF.Round(distance * 0.621371f, 1);
        }

        private static void PrintTripSummary(int distance, float distanceMiles, int travelTimeHours, int travelTimeMinutes, int stops, float fuelNeeded, float travelCost)
        {
            string summary = $"""
                             
                             ========= Travel Summary =========
                             Distance: {distance} km ({distanceMiles} miles)
                             Approximate time of travel: {travelTimeHours} hours {travelTimeMinutes} minutes
                             Recommended amount of stops: {stops}
                             Required amount of fuel: {fuelNeeded}L
                             Approximate cost of travel: {travelCost}$
                             """;

            Console.WriteLine(summary);
        }
    }
}

