using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Models
{
    internal partial class SelectionModel : ObservableObject
    {

        [ObservableProperty]
        public bool _firstPlayerVisibility;

        [ObservableProperty]
        public bool _secondPlayerVisibility;

        [ObservableProperty]
        public string _firstPlayerPlaceholder;

        [ObservableProperty]
        public string _secondPlayerPlaceholder;

        [ObservableProperty]
        public string _firstPlayerText;

        [ObservableProperty]
        public string _secondPlayerText;

        [ObservableProperty]
        public bool _startGameButtonVisibility;

        public SelectionModel()
        {
            FirstPlayerVisibility = false;
            SecondPlayerVisibility = false;
            FirstPlayerPlaceholder = string.Empty;
            SecondPlayerPlaceholder = string.Empty;
            FirstPlayerText = string.Empty;
            SecondPlayerText = string.Empty;
            StartGameButtonVisibility = false;
        }
    }
}
