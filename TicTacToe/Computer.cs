using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Computer(string name) : IPlayer
    {
        public string Name { get; } = name;
            
        public async Task<(int row, int col)> GetMoveAsync(char[,] grid, GameLogic logic)
            => await Task.Run(() => GetBestMove(grid, logic));

        private (int row, int col) GetBestMove(char[,] grid, GameLogic logic)
        => GameLogic.GetMoves(grid)
                            .Select((move) => new { move, score = GetMoveScore(GameLogic.ApplyMove(grid, move, logic.CurrentPlayerChar), logic, false) })
                            .MaxBy((item) => item.score)
                            .move;

        private int GetMoveScore(char[,] grid, GameLogic logic, bool useMax)
        {
            char symbol = logic.CurrentPlayerChar;

            if (GameLogic.IsGameOver(grid))
                switch (GameLogic.GetWinner(grid))
                {
                    case null:
                        return 0;
                    case 0:
                        return symbol == 'X' ? 1 : -1;
                    case 1:
                        return symbol == 'O' ? 1 : -1;
                }


            char moveMaker = useMax ? symbol : GetOpponent(symbol);
            var moveScores = GameLogic.GetMoves(grid)
                .Select((move) => GetMoveScore(GameLogic.ApplyMove(grid, move, moveMaker), logic, !useMax))
                .ToList();

            if (grid.Cast<char>().Count((item) => item == ' ') == 9)
                Debug.WriteLine("[" + string.Join(", ", moveScores) + "]");
            return useMax ? moveScores.Max() : moveScores.Min();
        }

        private char GetOpponent(char current) => current == 'X' ? 'O' : 'X';
    }
}
