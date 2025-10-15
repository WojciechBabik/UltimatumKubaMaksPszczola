using BeeHiveSimulator.Models;
using System;
using System.Xml.Linq;

namespace BeeHiveSimulator.Models
{
    public class Queen : Bee, ICaretaker
    {
        public int CaretakingCapacity => 100;
        public bool IsCaretaking { get; set; } = true;

        public Queen(string name, int age) : base(name, age, 50) { }

        public override void DoDailyWork(Hive hive)
        {
            if (!IsAlive) return;
            int eggs = Hive.Random.Next(10, 51);
            hive.YoungBees += eggs;
            hive.Log($"Królowa ({Name}): Złożyła {eggs} jaj.");
        }

        public override string GetRole() => "Queen";

        public void CareForYoung(int youngBeesCount) { }
    }
}

