using GameTheory.strategy;

namespace GameTheory
{
    // Represents the result of a single round in the game.
    public record RoundResult(
        int Round,
        ActionType ActionA,
        ActionType ActionB,
        int ScoreA,
        int ScoreB);

    // Represents the result of a match between two strategies.
    public record MatchResult(
        string PlayerA,
        string PlayerB,
        int TotalScoreA,
        int TotalScoreB,
        IReadOnlyList<RoundResult> Rounds);

    /// <summary>
    /// 
    /// </summary>
    internal class GameEngine
    {
        // Plays a match between two strategies for a specified number of rounds.
        public MatchResult Play(IStrategy playerA, IStrategy playerB, int numberOfRounds)
        {
            if (numberOfRounds <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(numberOfRounds),
                    "Number of rounds must be a positive integer.");
            }

            playerA.Reset();
            playerB.Reset();

            var historyA = new List<ActionType>();
            var historyB = new List<ActionType>();
            var roundResults = new List<RoundResult>();

            int totalScoreA = 0;
            int totalScoreB = 0;

            for (int round = 1; round <= numberOfRounds; round++)
            {
                ActionType actionA = playerA.ChooseAction(historyB);
                ActionType actionB = playerB.ChooseAction(historyA);

                (int scoreA, int scoreB) =
                    CalculateScore(actionA, actionB);

                totalScoreA += scoreA;
                totalScoreB += scoreB;

                roundResults.Add(new RoundResult(
                    round,
                    actionA,
                    actionB,
                    scoreA,
                    scoreB));

                historyA.Add(actionA);
                historyB.Add(actionB);
            }

            return new MatchResult(
                playerA.Name,
                playerB.Name,
                totalScoreA,
                totalScoreB,
                roundResults);
        }

        // Calculates the scores for two actions based on the payoff matrix.
        private static (int ScoreA, int ScoreB) CalculateScore(ActionType actionA, ActionType actionB)
        {
            return (actionA, actionB) switch
            {
                (ActionType.Cooperate, ActionType.Cooperate) => (3, 3),
                (ActionType.Defect, ActionType.Cooperate) => (5, 0),
                (ActionType.Cooperate, ActionType.Defect) => (0, 5),
                (ActionType.Defect, ActionType.Defect) => (1, 1),

                _ => throw new InvalidOperationException("Invalid action.")
            };
        }
    }
}
