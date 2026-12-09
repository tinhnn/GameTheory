using System;
using System.Collections.Generic;
using System.Text;

namespace GameTheory.strategy
{
    internal class LapStrategy : IStrategy
    {
        public string Name => "Lap";
        public ActionType ChooseAction(IReadOnlyList<ActionType> opponentHistory)
        {
            if (opponentHistory.Count % 2 == 0)
                return ActionType.Cooperate;
            else
                return ActionType.Defect;
        }
        public void Reset()
        {
            // Reset any internal state if necessary
        }
    }
}
