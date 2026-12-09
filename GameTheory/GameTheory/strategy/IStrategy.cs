
namespace GameTheory.strategy
{
    public enum ActionType
    {
        Cooperate = 0,
        Defect = 1
    }
    public interface IStrategy
    {
        string Name { get; }
        ActionType ChooseAction(IReadOnlyList<ActionType> opponentHistory);
        void Reset();
    }
}
