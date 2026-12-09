
namespace GameTheory.strategy
{
    internal class AlwaysCooperateStrategy : IStrategy
    {
        public string Name => "Always Cooperate";
        public ActionType ChooseAction(IReadOnlyList<ActionType> opponentHistory)
        {
            return ActionType.Cooperate;
        }
        public void Reset()
        {
            // Nothing
        }
    }
}
