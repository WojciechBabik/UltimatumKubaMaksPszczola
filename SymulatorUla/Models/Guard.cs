using System;

namespace BeeHiveSimulator.Models
{
    public class Guard : Bee, IDefender
    {
        public bool IsOnGuard { get; set; } = true;
        public int DefenseStrength => 15;

        public Guard(string name, int age) : base(name, age, 7) { }

        public override void DoDailyWork(Hive hive)
        {
            hive.Log($"Strażniczka ({Name}): Patroluje wejście.");
        }

        public void DefendHive(int attackStrength) { }
        public override string GetRole() => "Guard";
    }
}