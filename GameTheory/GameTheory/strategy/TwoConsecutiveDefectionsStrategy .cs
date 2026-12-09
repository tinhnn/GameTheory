
namespace GameTheory.strategy
{
    internal class TwoConsecutiveDefectionsStrategy : IStrategy
    {
        public string Name => "Two Consecutive Defections";
        public ActionType ChooseAction(IReadOnlyList<ActionType> opponentHistory)
        {
            if (opponentHistory.Count >= 2 &&
                opponentHistory[opponentHistory.Count - 1] == ActionType.Defect &&
                opponentHistory[opponentHistory.Count - 2] == ActionType.Defect)
            {
                return ActionType.Defect;
            }
            else
            {
                return ActionType.Cooperate;
            }
        }
        public void Reset()
        {
            // Nothing
        }
    }
}
