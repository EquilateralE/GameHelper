using System.Collections.ObjectModel;

namespace GameHelper.Models
{
    public class Turn
    {
        public int Number { get; set; }
        public Player ActivePlayer { get; set; } = null!;
        public ObservableCollection<Phase> Phases { get; set; } = new();
        public int CurrentPhaseIndex { get; set; } = 0;

        public Phase CurrentPhase => 
            (CurrentPhaseIndex >= 0 && CurrentPhaseIndex < Phases.Count)
                ? Phases[CurrentPhaseIndex]
                : null!;
    }
}
