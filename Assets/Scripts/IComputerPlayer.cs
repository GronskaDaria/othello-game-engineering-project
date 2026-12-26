using UnityEngine;

public interface IComputerPlayer
{
    Position FindBestMove(GameState state);
}