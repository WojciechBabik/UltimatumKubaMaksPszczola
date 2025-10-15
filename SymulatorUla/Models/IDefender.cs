namespace BeeHiveSimulator.Models
{
    public interface IDefender
    {
        void DefendHive(int attackStrength);
        int DefensiveStrength { get; }
        bool IsOnGuard { get; set; }
    }
}