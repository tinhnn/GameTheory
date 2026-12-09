using GameTheory.strategy;

namespace GameTheory
{
    // Represents the result of a single round in the game.
    public record TournamentStanding(
        string StrategyName,
        int MatchesPlayed,
        int Wins,
        int Draws,
        int Losses,
        int TotalScore);

    /// <summary>
    /// 
    /// </summary>
    internal class Tournament
    {
        private readonly GameEngine _gameEngine;

        public Tournament(GameEngine gameEngine)
        {
            _gameEngine = gameEngine;
        }

        // Runs a tournament among the provided strategies,
        // where each pair of strategies plays a match for a specified number of rounds.
        // The results of all matches are returned as a list of MatchResult objects.
        public List<MatchResult> Run(IReadOnlyList<IStrategy> strategies, int roundsPerMatch)
        {
            var results = new List<MatchResult>();

            // Each pair of strategies (themselves and the other strategies) only competes once.
            for (int i = 0; i < strategies.Count; i++)
            {
                for (int j = i; j < strategies.Count; j++)
                {
                    IStrategy playerA = strategies[i];
                    IStrategy playerB = strategies[j];

                    MatchResult result = _gameEngine.Play(
                        playerA,
                        playerB,
                        roundsPerMatch);

                    results.Add(result);
                }
            }

            return results;
        }

        // Builds the tournament standings based on the match results.
        public List<TournamentStanding> BuildStandings(
            IReadOnlyList<IStrategy> strategies,
            IReadOnlyList<MatchResult> matchResults)
        {
            var standings = strategies.ToDictionary(
                strategy => strategy.Name,
                strategy => new MutableStanding(strategy.Name));

            foreach (MatchResult match in matchResults)
            {
                MutableStanding standingA = standings[match.PlayerA];
                MutableStanding standingB = standings[match.PlayerB];

                standingA.MatchesPlayed++;
                standingB.MatchesPlayed++;

                standingA.TotalScore += match.TotalScoreA;
                standingB.TotalScore += match.TotalScoreB;

                if (match.TotalScoreA > match.TotalScoreB)
                {
                    standingA.Wins++;
                    standingB.Losses++;
                }
                else if (match.TotalScoreB > match.TotalScoreA)
                {
                    standingB.Wins++;
                    standingA.Losses++;
                }
                else
                {
                    standingA.Draws++;
                    standingB.Draws++;
                }
            }

            return standings.Values
                .OrderByDescending(x => x.TotalScore)
                .ThenByDescending(x => x.Wins)
                .Select(x => new TournamentStanding(
                    x.StrategyName,
                    x.MatchesPlayed,
                    x.Wins,
                    x.Draws,
                    x.Losses,
                    x.TotalScore))
                .ToList();
        }

        private class MutableStanding
        {
            public MutableStanding(string strategyName)
            {
                StrategyName = strategyName;
            }

            public string StrategyName { get; }
            public int MatchesPlayed { get; set; }
            public int Wins { get; set; }
            public int Draws { get; set; }
            public int Losses { get; set; }
            public int TotalScore { get; set; }
        }
    }
}
