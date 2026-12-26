using System;
using System.Collections.Generic;
using System.Linq;

public class MonteCarloPlayer : IComputerPlayer
{
    private class Node
    {
        public GameState State;
        public Node Parent;
        public Position Move;
        public Player PlayerWhoMoved;
        public List<Node> Children = new List<Node>();
        public List<Position> UntriedMoves;
        public int Visits;
        public double Wins;

        public Node(GameState state, Node parent, Position move, Player playerWhoMoved)
        {
            State = state;
            Parent = parent;
            Move = move;
            PlayerWhoMoved = playerWhoMoved;
            UntriedMoves = state.GameOver ? new List<Position>() : state.LegalMoves.Keys.ToList();
        }
    }

    private const double C = 1.41;
    private readonly int iterations;
    private readonly System.Random random = new System.Random();

    public MonteCarloPlayer(int iterations)
    {
        this.iterations = iterations;
    }

    public Position FindBestMove(GameState state)
    {
        Node root = new Node(state.Clone(), null, null, Player.None);

        for (int i = 0; i < iterations; i++)
        {
            // 1. Selekcja
            Node node = root;
            while (node.UntriedMoves.Count == 0 && node.Children.Count > 0)
            {
                node = SelectChild(node);
            }

            // 2. Rozszerzenie
            if (node.UntriedMoves.Count > 0)
            {
                int index = random.Next(node.UntriedMoves.Count);
                Position move = node.UntriedMoves[index];
                node.UntriedMoves.RemoveAt(index);

                GameState next = node.State.Clone();
                Player mover = next.CurrentPlayer;
                next.MakeMove(move, out _);

                Node child = new Node(next, node, move, mover);
                node.Children.Add(child);
                node = child;
            }

            // 3. Symulacja
            Player winner = Playout(node.State.Clone());

            // 4. Propagacja wsteczna
            while (node != null)
            {
                node.Visits++;
                if (winner == Player.None)
                {
                    node.Wins += 0.5;
                }
                else if (winner == node.PlayerWhoMoved)
                {
                    node.Wins += 1;
                }
                node = node.Parent;
            }
        }

        return root.Children.OrderByDescending(c => c.Visits).First().Move;
    }

    private Node SelectChild(Node node)
    {
        return node.Children
            .OrderByDescending(c => c.Wins / c.Visits + C * Math.Sqrt(Math.Log(node.Visits) / c.Visits))
            .First();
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