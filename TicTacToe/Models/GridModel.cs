using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls.PlatformConfiguration;

namespace TicTacToe.Models
{
    internal class GridModel : ObservableObject
    {
        private char[,] _gameGrid;

        public void ResetGrid()
        {
            GetGrid((grid) => { for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) grid[i, j] = ' '; });
        }

        public GridModel()
        {
            _gameGrid = new char[3, 3];
            ResetGrid();
        }


        /// <summary>
        /// Gets or sets a position of the grid.
        /// <br/>DO NOT USE FOR GAME LOGIC, it allows no control over the active player and is indexed one-dimensionally (Made for UI)...
        /// </summary>
        /// <param name="pos" > The one-dimensional position of the element to be indexed in the grid. </param>
        /// <returns> If using the get indexer, returns the element at the specified index </returns>
        public char this[int pos]
        {
            get
            {
                int x = pos / 3; int y = pos % 3;
                return _gameGrid[x, y];
            }

            set
            {
                int x = pos / 3; int y = pos % 3;
                _gameGrid[x, y] = value;

                OnPropertyChanged($"Item[{pos}]");
            }
        }

        /// <summary>
        /// This method allows the grid to be accessed by outside classes by passing it to a specified <see cref="Action{T}"/>
        /// </summary>
        /// <param name="action">The action that will make use of the grid</param>
        public void GetGrid(Action<char[,]> action)
        {
            char[,] oldGrid = _gameGrid.Clone() as char[,];

            action(_gameGrid);

            for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++)
            {
                if (oldGrid[i, j] != _gameGrid[i, j])
                {
                    OnPropertyChanged($"Item[{3 * i + j}]");
                }
            }
        }

        public char[,] GetClonedGrid() => (char[,])_gameGrid.Clone();
    }
}
