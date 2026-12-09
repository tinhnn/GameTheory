using GameTheory;
using GameTheory.strategy;

const int roundsPerMatch = 200;

var strategies = new List<IStrategy>
{
    new AlwaysCooperateStrategy(),
    new AlwaysDefectStrategy(),
    new TitForTatStrategy(),
    new RandomStrategy(),
    new TwoConsecutiveDefectionsStrategy(),
    new DefectFirstThenGrimAfterTwoStrategy(),
    new ToanStrategy(),
    new LapStrategy(),
    new ForgivingTitForTatStrategy(),
    new RevTitForTatStrategy(),
};

// Init GameEngine và Tournament
var gameEngine = new GameEngine();
var tournament = new Tournament(gameEngine);

List<MatchResult> matchResults = tournament.Run( strategies, roundsPerMatch);

Console.WriteLine("PRISONER'S DILEMMA TOURNAMENT");
Console.WriteLine($"Strategy number: {strategies.Count}");
Console.WriteLine($"Rounds per match: {roundsPerMatch}");
Console.WriteLine($"Total matches: {matchResults.Count}");
Console.WriteLine();

Console.WriteLine("MATCH RESULTS");
Console.WriteLine(new string('-', 75));

foreach (MatchResult match in matchResults)
{
    string result;

    if (match.TotalScoreA > match.TotalScoreB)
    {
        result = $"{match.PlayerA} win";
    }
    else if (match.TotalScoreB > match.TotalScoreA)
    {
        result = $"{match.PlayerB} win";
    }
    else
    {
        result = "draw";
    }

    Console.WriteLine(
        $"{match.PlayerA,-20} {match.TotalScoreA,5} " +
        $"vs {match.TotalScoreB,5} {match.PlayerB,-20} " +
        $"| {result}");
}

List<TournamentStanding> standings =
    tournament.BuildStandings(strategies, matchResults);

Console.WriteLine();
Console.WriteLine("TOURNAMENT STANDINGS");
Console.WriteLine(new string('-', 82));

Console.WriteLine(
    $"{"Rank",4} | " +
    $"{"Strategy",-20} | " +
    $"{"Matches",5} | " +
    $"{"Wins",5} | " +
    $"{"Draws",5} | " +
    $"{"Losses",5} | " +
    $"{"Total Score",10}");

Console.WriteLine(new string('-', 82));

for (int i = 0; i < standings.Count; i++)
{
    TournamentStanding standing = standings[i];

    Console.WriteLine(
        $"{i + 1,4} | " +
        $"{standing.StrategyName,-20} | " +
        $"{standing.MatchesPlayed,5} | " +
        $"{standing.Wins,5} | " +
        $"{standing.Draws,5} | " +
        $"{standing.Losses,5} | " +
        $"{standing.TotalScore,10}");
}