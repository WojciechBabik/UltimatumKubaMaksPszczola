using BeeHiveSimulator.Models;
using System;
using System.Xml.Linq;

namespace BeeHiveSimulator.Models
{
    public class Worker : Bee, INectarCollector, IDefender
    {
        public bool CanCollect => true;
        public int CollectionEfficiency => Hive.Random.Next(50, 151);
        public bool IsOnGuard { get; set; } = false;
        public int DefenseStrength => 8;

        public Worker(string name, int age) : base(name, age, 5) { }

        public override void DoDailyWork(Hive hive)
        {
            if (CanCollect)
            {
                int nectar = CollectNectar();
                hive.NectarCollected += nectar;
                hive.Log($"Robotnica ({Name}): Zebrała {nectar} nektaru.");
            }
        }

        public int CollectNectar() => Hive.Random.Next(50, 201);
        public void DefendHive(int attackStrength) { }
        public override string GetRole() => "Worker";
    }
}


