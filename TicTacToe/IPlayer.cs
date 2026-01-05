using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal interface IPlayer
    {
        public string Name { get; }

        public Task<(int row, int col)> GetMoveAsync(char[,] grid, GameLogic logic);
    }
}
