using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

public static class Experiments
{
    private const int OpeningMoves = 4;

    public static GameState RandomOpening(Random random)
    {
        GameState state = new GameState();
        for (int i = 0; i < OpeningMoves && !state.GameOver; i++)
        {
            var moves = state.LegalMoves.Keys.ToList();
            state.MakeMove(moves[random.Next(moves.Count)], out _);
        }
        return state;
    }

    public static string PlayMatch(string nameA, Func<IComputerPlayer> createA,
                                   string nameB, Func<IComputerPlayer> createB,
                                   int pairs, int seed, Action<int, int> progress = null)
    {
        StringBuilder csv = new StringBuilder();
        Random random = new Random(seed);
        int game = 0;

        for (int p = 0; p < pairs; p++)
        {
            GameState opening = RandomOpening(random);

            for (int swap = 0; swap < 2; swap++)
            {
                bool aIsBlack = swap == 0;
                IComputerPlayer black = aIsBlack ? createA() : createB();
                IComputerPlayer white = aIsBlack ? createB() : createA();

                GameState state = opening.Clone();
                long blackMs = 0, whiteMs = 0;
                int blackMoves = 0, whiteMoves = 0;
                Stopwatch sw = new Stopwatch();

                while (!state.GameOver)
                {
                    bool blackToMove = state.CurrentPlayer == Player.Black;
                    sw.Restart();
                    Position move = (blackToMove ? black : white).FindBestMove(state);
                    sw.Stop();

                    if (blackToMove) { blackMs += sw.ElapsedMilliseconds; blackMoves++; }
                    else { whiteMs += sw.ElapsedMilliseconds; whiteMoves++; }

                    state.MakeMove(move, out _);
                }

                string winner = state.Winner == Player.None ? "draw"
                    : (state.Winner == Player.Black) == aIsBlack ? nameA : nameB;

                csv.AppendLine(string.Join(",",
                    nameA + " vs " + nameB, ++game,
                    aIsBlack ? nameA : nameB, aIsBlack ? nameB : nameA,
                    winner,
                    state.DiscCount[Player.Black], state.DiscCount[Player.White],
                    blackMoves == 0 ? 0 : blackMs / blackMoves,
                    whiteMoves == 0 ? 0 : whiteMs / whiteMoves));

                progress?.Invoke(game, pairs * 2);
            }
        }

        return csv.ToString();
    }

    public const string MatchHeader = "match,game,black,white,winner,black_discs,white_discs,black_avg_ms,white_avg_ms";

    public static string BruteForceTiming(int[] emptiesList, int samples, int seed)
    {
        StringBuilder csv = new StringBuilder();
        csv.AppendLine("empties,sample,ms");
        Random random = new Random(seed);
        BruteForcePlayer brute = new BruteForcePlayer();

        foreach (int empties in emptiesList)
        {
            for (int s = 0; s < samples; s++)
            {
                GameState state = RandomPosition(random, empties);
                Stopwatch sw = Stopwatch.StartNew();
                brute.FindBestMove(state);
                sw.Stop();
                csv.AppendLine($"{empties},{s + 1},{sw.ElapsedMilliseconds}");
            }
        }

        return csv.ToString();
    }

    public static string EndgameAccuracy(Dictionary<string, Func<IComputerPlayer>> players,
                                         int empties, int positions, int seed)
    {
        StringBuilder csv = new StringBuilder();
        csv.AppendLine("position,player,chosen_score,optimal_score,is_optimal");
        Random random = new Random(seed);
        BruteForcePlayer brute = new BruteForcePlayer();

        for (int i = 0; i < positions; i++)
        {
            GameState state = RandomPosition(random, empties);
            Player me = state.CurrentPlayer;

            Dictionary<Position, int> scores = new Dictionary<Position, int>();
            foreach (Position move in state.LegalMoves.Keys)
            {
                GameState copy = state.Clone();
                copy.MakeMove(move, out _);
                scores[move] = brute.Search(copy, me);
            }
            int optimal = scores.Values.Max();

            foreach (var entry in players)
            {
                Position chosen = entry.Value().FindBestMove(state);
                int score = scores[chosen];
                csv.AppendLine($"{i + 1},{entry.Key},{score},{optimal},{(score == optimal ? 1 : 0)}");
            }
        }

        return csv.ToString();
    }

    private static GameState RandomPosition(Random random, int empties)
    {
        while (true)
        {
            GameState state = new GameState();
            while (!state.GameOver && 64 - state.DiscCount[Player.Black] - state.DiscCount[Player.White] > empties)
            {
                var moves = state.LegalMoves.Keys.ToList();
                state.MakeMove(moves[random.Next(moves.Count)], out _);
            }
            if (!state.GameOver)
            {
                return state;
            }
        }
    }
}
