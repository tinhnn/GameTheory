
namespace GameTheory.strategy
{
    internal class DefectFirstThenGrimAfterTwoStrategy : IStrategy
    {
        private bool _defectForever;

        public string Name => "Defect First, Grim After Two";

        public ActionType ChooseAction(
            IReadOnlyList<ActionType> opponentHistory)
        {
            // if the strategy is in the "defect forever" state, always defect.
            if (_defectForever)
            {
                return ActionType.Defect;
            }

            // Initially defect on the first move.
            if (opponentHistory.Count == 0)
            {
                return ActionType.Defect;
            }

            // Check if the opponent has defected in the last two rounds. If so, switch to "defect forever" state.
            if (opponentHistory.Count >= 2)
            {
                ActionType lastAction = opponentHistory[^1];
                ActionType previousAction = opponentHistory[^2];

                bool opponentDefectedTwice =
                    lastAction == ActionType.Defect &&
                    previousAction == ActionType.Defect;

                if (opponentDefectedTwice)
                {
                    _defectForever = true;
                    return ActionType.Defect;
                }
            }

            // After the first move, default to cooperating.
            return ActionType.Cooperate;
        }

        public void Reset()
        {
            // default to not defecting forever at the start of a new match.
            _defectForever = false;
        }
    }
}
