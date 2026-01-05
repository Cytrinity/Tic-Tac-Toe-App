using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TicTacToe.Models
{
    internal partial class GameModel : ObservableObject
    {
        [ObservableProperty]
        public string _gameInfo;

        [NotifyPropertyChangedFor(nameof(GameInfoPadding))]
        [ObservableProperty]
        private bool _playAgainButtonVisible;

        public int GameInfoPadding
        {
            get => PlayAgainButtonVisible ? 10 : 50;
        }

        public GridModel Grid { get; set; }

        public GameModel()
        {
            GameInfo = "";
            PlayAgainButtonVisible = false;
            Grid = new GridModel();
        }
    }
}