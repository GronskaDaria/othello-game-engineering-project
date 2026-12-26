using System;

public class BruteForcePlayer : IComputerPlayer
{
    public Position FindBestMove(GameState state)
    {
        Player me = state.CurrentPlayer;
        Position bestMove = null;
        int bestScore = int.MinValue;

        foreach (Position move in state.LegalMoves.Keys)
        {
            GameState copy = state.Clone();
            copy.MakeMove(move, out _);
            int score = Search(copy, me);

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }

        return bestMove;
    }

    private int Search(GameState state, Player me)
    {
        if (state.GameOver)
        {
            return state.DiscCount[me] - state.DiscCount[me.Opponent()];
        }

        bool myTurn = state.CurrentPlayer == me;
        int best = myTurn ? int.MinValue : int.MaxValue;

        foreach (Position move in state.LegalMoves.Keys)
        {
            GameState copy = state.Clone();
            copy.MakeMove(move, out _);
            int score = Search(copy, me);

            if (myTurn)
                best = Math.Max(best, score);
            else
                best = Math.Min(best, score);
        }

        return best;
    }
}