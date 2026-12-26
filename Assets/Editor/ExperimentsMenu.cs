using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ExperimentsMenu
{
    private const int Seed = 2026;
    private const int PairsPerMatch = 25;

    private static string ResultsFolder
    {
        get
        {
            string folder = Path.Combine(Application.dataPath, "..", "Results");
            Directory.CreateDirectory(folder);
            return folder;
        }
    }

    [MenuItem("Othello/Experiments/1. Turniej AI")]
    public static void RunTournament()
    {
        var matches = new List<(string, Func<IComputerPlayer>, string, Func<IComputerPlayer>)>
        {
            ("Minimax1", () => new ComputerPlayer(1), "Minimax3", () => new ComputerPlayer(3)),
            ("Minimax3", () => new ComputerPlayer(3), "Minimax5", () => new ComputerPlayer(5)),
            ("Minimax3", () => new ComputerPlayer(3), "MCTS50", () => new MonteCarloPlayer(50)),
            ("Minimax5", () => new ComputerPlayer(5), "MCTS750", () => new MonteCarloPlayer(750)),
        };

        StringBuilder csv = new StringBuilder();
        csv.AppendLine(Experiments.MatchHeader);

        try
        {
            for (int m = 0; m < matches.Count; m++)
            {
                var (nameA, createA, nameB, createB) = matches[m];
                string title = $"Mecz {m + 1}/{matches.Count}: {nameA} vs {nameB}";

                csv.Append(Experiments.PlayMatch(nameA, createA, nameB, createB, PairsPerMatch, Seed + m,
                    (game, total) =>
                    {
                        if (EditorUtility.DisplayCancelableProgressBar(title, $"Partia {game}/{total}", (float)game / total))
                        {
                            throw new OperationCanceledException();
                        }
                    }));
            }
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Turniej przerwany, zapisuje rozegrane partie.");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        Save("tournament.csv", csv.ToString());
    }

    [MenuItem("Othello/Experiments/2. Czas brute force")]
    public static void RunBruteForceTiming()
    {
        EditorUtility.DisplayProgressBar("Brute force", "Pomiar czasu...", 0.5f);
        try
        {
            Save("brute_force_timing.csv", Experiments.BruteForceTiming(new[] { 4, 6, 8, 9, 10, 11 }, 5, Seed));
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    [MenuItem("Othello/Experiments/3. Dokladnosc w koncowce")]
    public static void RunEndgameAccuracy()
    {
        var players = new Dictionary<string, Func<IComputerPlayer>>
        {
            { "Minimax3", () => new ComputerPlayer(3) },
            { "Minimax5", () => new ComputerPlayer(5) },
            { "MCTS50", () => new MonteCarloPlayer(50) },
            { "MCTS750", () => new MonteCarloPlayer(750) },
        };

        EditorUtility.DisplayProgressBar("Koncowka", "Porownanie z brute force...", 0.5f);
        try
        {
            Save("endgame_accuracy.csv", Experiments.EndgameAccuracy(players, 9, 100, Seed));
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    private static void Save(string fileName, string content)
    {
        string path = Path.Combine(ResultsFolder, fileName);
        File.WriteAllText(path, content);
        Debug.Log("Zapisano: " + Path.GetFullPath(path));
    }
}
