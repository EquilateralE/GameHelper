using System.Collections.ObjectModel;

namespace GameHelper.Models
{
    public class Game
    {
        public Player PlayerOne { get; set; } = new();
        public Player PlayerTwo { get; set; } = new();
        public int MaxTurns { get; set; } = 5;
        public ObservableCollection<Turn> Turns { get; set; } = new();
        public int CurrentTurnIndex { get; set; } = 0;
        public ObservableCollection<GameNote> Notes { get; set; } = new();

        public Turn CurrentTurn =>
            (CurrentTurnIndex >= 0 && CurrentTurnIndex < Turns.Count)
                ? Turns[CurrentTurnIndex]
                : null!;
    }
}
