using GameHelper.Commands;
using GameHelper.Models;
using GameHelper.Services;
using System;
using System.Collections.ObjectModel;
using System.Timers;
using System.Windows.Input;

namespace GameHelper.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly GameService _gameService = new();
        private Game _game = null!;
        private string _newNoteText = string.Empty;
        private int _timerSeconds;
        private readonly System.Timers.Timer _timer;

        public Game Game
        {
            get => _game;
            private set
            {
                _game = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentTurn));
                OnPropertyChanged(nameof(CurrentPhase));
                OnPropertyChanged(nameof(Notes));
            }
        }

        public Turn CurrentTurn => Game.CurrentTurn;
        public Phase CurrentPhase => Game.CurrentTurn.CurrentPhase;

        public ObservableCollection<GameNote> Notes => Game.Notes;

        public string CurrentTurnDisplay =>
            $"Tour {CurrentTurn.Number} - Joueur actif : {CurrentTurn.ActivePlayer.Name}";

        public string CurrentPhaseDisplay =>
            $"Phase : {CurrentPhase.Type}";

        public string NewNoteText
        {
            get => _newNoteText;
            set
            {
                if (_newNoteText != value)
                {
                    _newNoteText = value;
                    OnPropertyChanged();
                }
            }
        }

        public int TimerSeconds
        {
            get => _timerSeconds;
            set
            {
                if (_timerSeconds != value)
                {
                    _timerSeconds = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TimerDisplay));
                }
            }
        }

        public string TimerDisplay =>
            $"{TimerSeconds / 60:D2}:{TimerSeconds % 60:D2}";

        public ICommand NextPhaseCommand { get; }
        public ICommand AddNoteCommand { get; }
        public ICommand IncreaseScoreP1Command { get; }
        public ICommand IncreaseScoreP2Command { get; }
        public ICommand DecreaseScoreP1Command { get; }
        public ICommand DecreaseScoreP2Command { get; }
        public ICommand ResetTimerCommand { get; }

        public MainViewModel()
        {
            Game = _gameService.CreateNewGame("Joueur 1", "Joueur 2", 5);

            NextPhaseCommand = new RelayCommand(_ => GoToNextPhase());
            AddNoteCommand = new RelayCommand(_ => AddNote(), _ => !string.IsNullOrWhiteSpace(NewNoteText));
            IncreaseScoreP1Command = new RelayCommand(_ => Game.PlayerOne.Score++);
            IncreaseScoreP2Command = new RelayCommand(_ => Game.PlayerTwo.Score++);
            DecreaseScoreP1Command = new RelayCommand(_ => Game.PlayerOne.Score--);
            DecreaseScoreP2Command = new RelayCommand(_ => Game.PlayerTwo.Score--);
            ResetTimerCommand = new RelayCommand(_ => TimerSeconds = 0);

            _timer = new System.Timers.Timer(1000);
            _timer.Elapsed += (s, e) => TimerSeconds++;
            _timer.Start();
        }

        private void GoToNextPhase()
        {
            bool stillPlaying = _gameService.MoveToNextPhase(Game);
            OnPropertyChanged(nameof(CurrentTurn));
            OnPropertyChanged(nameof(CurrentPhase));
            OnPropertyChanged(nameof(CurrentTurnDisplay));
            OnPropertyChanged(nameof(CurrentPhaseDisplay));

            if (!stillPlaying)
            {
                // Partie terminée – tu peux ajouter une popup plus tard
                _timer.Stop();
            }
        }

        private void AddNote()
        {
            var note = new GameNote
            {
                TurnNumber = CurrentTurn.Number,
                PhaseName = CurrentPhase.Type.ToString(),
                Text = NewNoteText,
                CreatedAt = DateTime.Now
            };

            Game.Notes.Add(note);
            NewNoteText = string.Empty;
        }
    }
}
