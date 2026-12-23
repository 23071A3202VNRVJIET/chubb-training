using System;

namespace Adv_Csharp
{
    public delegate decimal DeliveryCharge(double distance);

    public class DeliveryChargesDemo
    {
        // Named methods
        public static decimal StandardDelivery(double distance) => (decimal)distance * 10;
        public static decimal ExpressDelivery(double distance) => (decimal)distance * 20;
        public static decimal PremiumDelivery(double distance) => (decimal)distance * 30;

        // 1. Method accepting distance and a delegate
        public void CalculateDelivery(string deliveryType, double distance, DeliveryCharge chargeCalculator)
        {
            decimal cost = chargeCalculator(distance);
            Console.WriteLine($"   {deliveryType} ({distance} km): ₹{cost}");
        }

        public void Run()
        {
            Console.WriteLine("=== Exercise 2: Delivery Charges using Delegates ===");
            double distance = 25;

            // 2. Using named methods
            Console.WriteLine("\nUsing named methods:");
            CalculateDelivery("Standard", distance, StandardDelivery);
            CalculateDelivery("Express", distance, ExpressDelivery);
            CalculateDelivery("Premium", distance, PremiumDelivery);

            // 3 & 4. Replacing calculation methods with lambda expressions
            Console.WriteLine("\nUsing lambda expressions:");
            DeliveryCharge standardLambda = d => (decimal)d * 10;
            DeliveryCharge expressLambda = d => (decimal)d * 20;
            DeliveryCharge premiumLambda = d => (decimal)d * 30;

            CalculateDelivery("Standard", distance, standardLambda);
            CalculateDelivery("Express", distance, expressLambda);
            CalculateDelivery("Premium", distance, premiumLambda);

            Console.WriteLine();
        }
    }
}