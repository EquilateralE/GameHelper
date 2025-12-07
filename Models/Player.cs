using System.ComponentModel;

namespace GameHelper.Models
{
    public class Player : INotifyPropertyChanged
    {
        private int _score;

        public string Name { get; set; } = string.Empty;

        public int Score
        {
            get => _score;
            set
            {
                if (_score != value)
                {
                    _score = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Score)));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
