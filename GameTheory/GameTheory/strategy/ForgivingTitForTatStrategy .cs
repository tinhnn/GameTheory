using System;
using System.Collections.Generic;
using System.Text;

namespace GameTheory.strategy
{
    internal class ForgivingTitForTatStrategy : IStrategy
    {
        private int _opponentDefectionCount;

        public string Name => "better Tit For Tat";

        public ActionType ChooseAction(
            IReadOnlyList<ActionType> opponentHistory)
        {
            // Lượt đầu tiên luôn hợp tác.
            if (opponentHistory.Count == 0)
            {
                return ActionType.Cooperate;
            }

            ActionType opponentLastAction = opponentHistory[^1];

            // Đối thủ vừa hợp tác thì mình cũng hợp tác.
            if (opponentLastAction == ActionType.Cooperate)
            {
                return ActionType.Cooperate;
            }

            // Đối thủ vừa phản bội.
            _opponentDefectionCount++;

            // Tha thứ ở lần phản bội thứ 10, 20, 30...
            bool shouldForgive =
                _opponentDefectionCount % 10 == 0;

            return shouldForgive
                ? ActionType.Cooperate
                : ActionType.Defect;
        }

        public void Reset()
        {
            // Bắt đầu trận mới thì đếm lại từ đầu.
            _opponentDefectionCount = 0;
        }
    }
}
