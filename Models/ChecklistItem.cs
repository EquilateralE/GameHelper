using System.ComponentModel;

namespace GameHelper.Models
{
    public class ChecklistItem : INotifyPropertyChanged
    {
        private bool _isChecked;

        public string Text { get; set; } = string.Empty;

        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked)));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
