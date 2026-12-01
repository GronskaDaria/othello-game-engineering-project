using System.Linq;

public class MonteCarloPlayer
{
    private readonly int simulations;
    private readonly System.Random random = new System.Random();

    public MonteCarloPlayer(int simulations)
    {
        this.simulations = simulations;
    }

    public Position FindBestMove(GameState state)
    {
        Player me = state.CurrentPlayer;
        Position bestMove = null;
        double bestRate = -1;

        foreach (Position move in state.LegalMoves.Keys)
        {
            int wins = 0;

            for (int i = 0; i < simulations; i++)
            {
                GameState copy = state.Clone();
                copy.MakeMove(move, out _);

                if (Playout(copy) == me)
                {
                    wins++;
                }
            }

            double rate = (double)wins / simulations;

            if (rate > bestRate)
            {
                bestRate = rate;
                bestMove = move;
            }
        }

        return bestMove;
    }

    private Player Playout(GameState state)
    {
        while (!state.GameOver)
        {
            var moves = state.LegalMoves.Keys.ToList();
            Position randomMove = moves[random.Next(moves.Count)];
            state.MakeMove(randomMove, out _);
        }

        return state.Winner;
    }
}