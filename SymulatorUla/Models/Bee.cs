using BeeHiveSimulator.Models;
using System;
using System.Xml.Linq;

namespace BeeHiveSimulator.Models
{
    public abstract class Bee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int DailyHoneyConsumption  { get; set; }
        public bool IsAlive { get; set; }

        public Bee(string name, int age, int honeyConsumption)
        {
            Name = name;
            Age = age;

        }

        public abstract void DoDailyWork(Hive hive);
        public abstract string GetRole();

        public virtual void PassDay()
        {
            Age++;
        }

    }

    




}







