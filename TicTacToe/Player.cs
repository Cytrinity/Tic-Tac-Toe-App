using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Player(string name) : IPlayer
    {
        private TaskCompletionSource<(int row, int col)>? _taskCompletionSource;
        public string Name { get; } = name;

        public async Task<(int row, int col)> GetMoveAsync(char[,] grid, GameLogic logic)
        {
            _taskCompletionSource = new();

            return await _taskCompletionSource.Task;
        }

        public void SetMove(char[,] grid, (int row, int col) move)
        {
            if (_taskCompletionSource == null || _taskCompletionSource.Task.IsCompleted) return;
            if (grid[move.row, move.col] == ' ') _taskCompletionSource.SetResult(move);
        }
    }
}
