using System;

namespace BeeHiveSimulator.Services
{
    public static class RandomEvents
    {
        private static Random random = new Random();

        public static bool IsRainyDay() => random.NextDouble() < 0.1;
        public static bool IsAttack() => random.NextDouble() < 0.05;
    }
}
