using System;
using System.Collections.Generic;
using System.Text;

namespace GameTheory.strategy
{
    internal class ToanStrategy : IStrategy
    {
        public string Name => "Toan";
        public ActionType ChooseAction(IReadOnlyList<ActionType> opponentHistory)
        {
            if(opponentHistory.Count %2 == 0)
                return ActionType.Defect;
            else
                return ActionType.Cooperate;
        }
        public void Reset()
        {
            // Reset any internal state if necessary
        }
    }
}
