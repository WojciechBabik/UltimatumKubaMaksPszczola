using System;
using System.Collections.Generic;
using System.Linq;
using BeeHiveSimulator.Services;

namespace BeeHiveSimulator.Models
{
    public class Hive
    {
        public static Random Random = new Random();
        public List<Bee> Bees { get; set; } = new List<Bee>();
        public int HoneyStored { get; set; } = 500;
        public int NectarCollected { get; set; }
        public int YoungBees { get; set; } = 20;
        public bool IsAlive { get; private set; } = true;
        public int Day { get; set; } = 1;

        public void Initialize()
        {
            Bees.Add(new Queen("Q001", Random.Next(1, 11)));
            for (int i = 1; i <= 40; i++) Bees.Add(new Worker($"W{i:000}", Random.Next(1, 11)));
            for (int i = 1; i <= 8; i++) Bees.Add(new Drone($"D{i:000}", Random.Next(1, 11)));
            for (int i = 1; i <= 5; i++) Bees.Add(new Guard($"G{i:000}", Random.Next(1, 11)));
        }

        public void PassDay()
        {
            Console.WriteLine($"=== DZIEŃ {Day} ===");
            foreach (var bee in Bees.Where(b => b.IsAlive)) bee.DoDailyWork(this);
            ConvertNectarToHoney();
            JsonLogger.LogEvent(Day, $"Podsumowanie dnia {Day}");
            Day++;
            if (Day > 30) IsAlive = false;
        }

        public void ConvertNectarToHoney()
        {
            HoneyStored += NectarCollected;
            NectarCollected = 0;
        }

        public void Log(string message)
        {
            Console.WriteLine(message);
            JsonLogger.LogEvent(Day, message);
        }
    }
}