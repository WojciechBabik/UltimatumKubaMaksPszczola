namespace BeeHiveSimulator.Models
{
    public interface INectarCollector
    {
        void CollectNectar();
        int CollectionEfficiency { get; }
        bool CanCollect { get; }
    }
}