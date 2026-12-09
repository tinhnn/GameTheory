
namespace GameTheory.strategy
{
    internal class RevTitForTatStrategy : IStrategy
    {
        public string Name => "Rev Tit For Tat";
        public ActionType ChooseAction(IReadOnlyList<ActionType> opponentHistory)
        {
            if (opponentHistory.Count == 0)
            {
                return ActionType.Cooperate;
            }
            else
            {
                return opponentHistory[opponentHistory.Count - 1] == ActionType.Defect ? ActionType.Cooperate : ActionType.Defect;
            }
        }
        public void Reset()
        {
            // Nothing
        }
    }
}
