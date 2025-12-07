using System.Collections.ObjectModel;

namespace GameHelper.Models
{
    public class Phase
    {
        public PhaseType Type { get; set; }
        public ObservableCollection<ChecklistItem> Checklist { get; set; } = new();
        public override string ToString() => Type.ToString();
    }
}
