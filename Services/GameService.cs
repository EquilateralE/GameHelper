using GameHelper.Models;
using System.Collections.ObjectModel;

namespace GameHelper.Services
{
    public class GameService
    {
        public Game CreateNewGame(string playerOneName, string playerTwoName, int maxTurns = 5)
        {
            var game = new Game
            {
                PlayerOne = new Player { Name = playerOneName },
                PlayerTwo = new Player { Name = playerTwoName },
                MaxTurns = maxTurns,
                Turns = new ObservableCollection<Turn>()
            };

            for (int i = 1; i <= maxTurns; i++)
            {
                var activePlayer = (i % 2 == 1) ? game.PlayerOne : game.PlayerTwo;
                var turn = new Turn
                {
                    Number = i,
                    ActivePlayer = activePlayer,
                    Phases = CreateStandardPhases()
                };
                game.Turns.Add(turn);
            }

            return game;
        }

        private ObservableCollection<Phase> CreateStandardPhases()
        {
            return new ObservableCollection<Phase>
            {
                new Phase
                {
                    Type = PhaseType.Command,
                    Checklist =
                    {
                        new ChecklistItem { Text = "Générer les CP / effets de début de tour" },
                        new ChecklistItem { Text = "Rappels d’auras et buffs persos" }
                    }
                },
                new Phase
                {
                    Type = PhaseType.Movement,
                    Checklist =
                    {
                        new ChecklistItem { Text = "Bouger les unités" },
                        new ChecklistItem { Text = "Déclarer les Avances" },
                        new ChecklistItem { Text = "Vérifier les lignes de vue potentielles" }
                    }
                },
                new Phase
                {
                    Type = PhaseType.Shooting,
                    Checklist =
                    {
                        new ChecklistItem { Text = "Déclarer toutes les cibles" },
                        new ChecklistItem { Text = "Utiliser les stratagèmes de tir importants" },
                    }
                },
                new Phase
                {
                    Type = PhaseType.Charge,
                    Checklist =
                    {
                        new ChecklistItem { Text = "Déclarer toutes les charges" },
                        new ChecklistItem { Text = "Résoudre les contre-tirs" }
                    }
                },
                new Phase
                {
                    Type = PhaseType.Fight,
                    Checklist =
                    {
                        new ChecklistItem { Text = "Choisir l’ordre de combat" },
                        new ChecklistItem { Text = "Utiliser les stratagèmes de mêlée clefs" }
                    }
                },
                new Phase
                {
                    Type = PhaseType.Battleshock,
                    Checklist =
                    {
                        new ChecklistItem { Text = "Faire les tests de Battleshock" },
                        new ChecklistItem { Text = "Mettre à jour les unités sous choc" }
                    }
                },
                new Phase
                {
                    Type = PhaseType.EndOfTurn,
                    Checklist =
                    {
                        new ChecklistItem { Text = "Compter les objectifs" },
                        new ChecklistItem { Text = "Appliquer les règles de fin de tour" }
                    }
                }
            };
        }

        public bool MoveToNextPhase(Game game)
        {
            var turn = game.CurrentTurn;
            if (turn.CurrentPhaseIndex < turn.Phases.Count - 1)
            {
                turn.CurrentPhaseIndex++;
                return true;
            }

            return MoveToNextTurn(game);
        }

        public bool MoveToNextTurn(Game game)
        {
            if (game.CurrentTurnIndex < game.Turns.Count - 1)
            {
                game.CurrentTurnIndex++;
                game.CurrentTurn.CurrentPhaseIndex = 0;
                return true;
            }

            // Partie terminée
            return false;
        }
    }
}
