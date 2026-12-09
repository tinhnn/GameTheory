
namespace GameTheory.strategy
{
    internal class TitForTatStrategy : IStrategy
    {
        public string Name => "Tit For Tat";
        public ActionType ChooseAction(IReadOnlyList<ActionType> opponentHistory)
        {
            if (opponentHistory.Count == 0)
            {
                return ActionType.Cooperate;
            }
            else
            {
                return opponentHistory[opponentHistory.Count - 1];
            }
        }
        public void Reset()
        {
            // Nothing
        }
    }
}
