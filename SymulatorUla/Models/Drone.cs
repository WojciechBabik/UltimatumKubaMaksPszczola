using System;

namespace BeeHiveSimulator.Models
{
    public class Drone : Bee, ICaretaker
    {
        public int CaretakingCapacity => 10;
        public bool IsCaretaking { get; set; } = true;

        public Drone(string name, int age) : base(name, age, 8) { }

        public override void DoDailyWork(Hive hive)
        {
            hive.Log($"Truteń ({Name}): Opiekuje się młodymi.");
        }

        public void CareForYoung(int youngBeesCount) { }
        public override string GetRole() => "Drone";
    }
}
