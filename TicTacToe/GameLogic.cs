using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.Models;
using TicTacToe.Views;

namespace TicTacToe
{
    class GameLogic
    {
        private int _currentPlayerPos;
        public char CurrentPlayerChar { get => _currentPlayerPos == 0 ? 'X' : 'O'; }
        public IPlayer CurrentPlayer { get => _players[_currentPlayerPos]; }
        private IPlayer[] _players;
        private GridModel _grid;
        private GamePage _page;
        private GameModel _model;

        public GameLogic(GamePage page, IPlayer[] players)
        {
            if (players.Length != 2) throw new ArgumentException("Must have 2 players");
            _players = players;
            _currentPlayerPos = 0;

            _page = page;
            _model = (GameModel)_page.BindingContext;
            _grid = _model.Grid;
        }

        public async void RunGame()
        {
            _currentPlayerPos = 0;
            _model.PlayAgainButtonVisible = false;

            do await MakeNextMove();
            while (!IsGameOver(_grid.GetClonedGrid()));

            Debug.WriteLine("Logic Ended");

            char[,] finalGrid = _grid.GetClonedGrid();


            if (GetWinner(finalGrid) is int winner)
                _model.GameInfo = $"Game Over! {_players[winner].Name} won!";
            else
                _model.GameInfo = $"Game Over! Tie!";

            _model.PlayAgainButtonVisible = true;
        }

        public async Task MakeNextMove()
        {
            var move = await CurrentPlayer.GetMoveAsync(_grid.GetClonedGrid(), this);

            _grid.GetGrid((grid) => grid[move.row, move.col] = CurrentPlayerChar);

            _currentPlayerPos = (_currentPlayerPos + 1) % 2; // 2 is _players.Length
        }

        public void SwapOrder()
        {
            _players = _players.Reverse().ToArray();
        }

        public static bool IsGameOver(char[,] grid)
        {
            return GetWinner(grid) != null || !grid.Cast<char>().Contains(' ');
        }

        public static int? GetWinner(char[,] grid)
        {
            (int rowInc, int colInc, Func<int, int, bool> rowCondition, Func<int, int, bool> colCondition)[] winningArrangements = [
                (1, 0, (row, length) => row < length - 2, (col, length) => true),
                (0, 1, (row, length) => true, (col, length) => col < length - 2),
                (1, 1, (row, length) => row < length - 2, (col, length) => col < length - 2),
                (1, -1, (row, length) => row < length - 2, (col, length) => col >= 2)
                ];

            for (int i = 0; i < grid.GetLength(0); i++) for (int j = 0; j < grid.GetLength(1); j++)
                {
                    foreach (var arrangement in winningArrangements)
                    {
                        if (!arrangement.rowCondition(i, grid.GetLength(0)) || !arrangement.colCondition(j, grid.GetLength(1))) continue;

                        var sequence = new char[3];
                        for (int m = 0; m < 3; m++) sequence[m] = grid[arrangement.rowInc * m + i, arrangement.colInc * m + j];

                        if (sequence.ToHashSet().Count == 1 && sequence[0] != ' ') return sequence[0] == 'X' ? 0 : 1;
                    }
                }

            return null;
        }

        public static List<(int row, int col)> GetMoves(char[,] grid)
            => grid.Cast<char>()
            .Select((value, index) => new { value, index })
            .Where((item) => item.value == ' ')
            .Select((item) => (item.index / 3, item.index % 3))
            .ToList();

        public static char[,] ApplyMove(char[,] grid, (int row, int col) move, char moveMaker)
        {
            char[,] newGrid = (char[,])grid.Clone();
            if (grid[move.row, move.col] == ' ') newGrid[move.row, move.col] = moveMaker;
            return newGrid;
        }
    }
}
