
namespace GameTheory.strategy
{
    internal class RandomStrategy : IStrategy
    {
        private readonly Random _random = new();

        public string Name => "Random";

        public ActionType ChooseAction(
            IReadOnlyList<ActionType> opponentHistory)
        {
            return _random.Next(2) == 0
                ? ActionType.Cooperate
                : ActionType.Defect;
        }

        public void Reset()
        {
            // Nothing
        }
    }
}
