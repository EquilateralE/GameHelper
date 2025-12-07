using System;

namespace GameHelper.Models
{
    public class GameNote
    {
        public int TurnNumber { get; set; }
        public string PhaseName { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public override string ToString() =>
            $"T{TurnNumber} [{PhaseName}] - {Text}";
    }
}
