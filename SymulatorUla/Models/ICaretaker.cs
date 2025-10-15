namespace BeeHiveSimulator.Models
{
    public interface ICareTaker
    {
        void CareForYoung(int yougBeesCount);
        int CaretakingCapacity { get; }
        bool IsCaretaking { get; set; }
    }
}