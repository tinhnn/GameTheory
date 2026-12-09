
namespace GameTheory.strategy
{
    internal class AlwaysDefectStrategy : IStrategy
    {
        public string Name => "Always Defect";

        public ActionType ChooseAction(
            IReadOnlyList<ActionType> opponentHistory)
        {
            return ActionType.Defect;
        }

        public void Reset()
        {
            // Nothing
        }
    }
}
