using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using System.ComponentModel;
using TicTacToe.Models;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TicTacToe.Views;

public partial class GamePage : ContentPage, IQueryAttributable
{
    private GameLogic _logic;
    private bool _useComputer;
    private string _name1;
    private string _name2;

	private void InitializeGridTapRecognizers()
	{
        for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++)
            {
                int pos = i * 3 + j;
                Border border = (Border) TicTacToeGrid.Children[pos];

                TapGestureRecognizer tapGestureRecognizer = new();

                int x = 3 * i + j;
                tapGestureRecognizer.Tapped += (sender, args) => GridTileTapped(sender, args, x);
                border.GestureRecognizers.Add(tapGestureRecognizer);
            }
    }
    public GamePage()
    {
        InitializeComponent();

        InitializeGridTapRecognizers();

        BindingContext = new GameModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _logic = new(this, [new Player(_name1), _useComputer ? new Computer(_name2) : new Player(_name2)]);
        ((GameModel)BindingContext).GameInfo = "New Game Started...";
        _logic.RunGame();
    }

    public void GridTileTapped(object? sender, EventArgs e, int pos)
	{
        if (_logic.CurrentPlayer is not Player player) return;
        GridModel grid = ((GameModel) BindingContext).Grid;

        player.SetMove(grid.GetClonedGrid(), (pos / 3, pos % 3));
	}

    private void OnPageSizeChanged(object sender, EventArgs e)
    {
        double size = Math.Min(this.Width, this.Height);

        TicTacToeGrid.RowDefinitions.Clear();
        TicTacToeGrid.ColumnDefinitions.Clear();
        for (int i = 0; i < 3; i++)
        {
            TicTacToeGrid.RowDefinitions.Add(new RowDefinition(0.2 * size));
            TicTacToeGrid.ColumnDefinitions.Add(new ColumnDefinition(0.2 * size));
        }

        TicTacToeGrid.RowSpacing = -0.002 * size;
        TicTacToeGrid.ColumnSpacing = -0.002 * size;
        TicTacToeGrid.Margin = -0.002 * size;

        for (int n = 0; n < TicTacToeGrid.Children.Count(); n++)
        {
            int j = n % 3;
            int i = n / 3;
            Border border = (Border) TicTacToeGrid.Children[n];
            object borderShape = border.StrokeShape;

            if (borderShape is RoundRectangle roundRect)
            {
                roundRect.CornerRadius = new CornerRadius(
                    i == 0 && j == 0 ? 0.02 * size : 0,
                    i == 0 && j == 2 ? 0.02 * size : 0,
                    i == 2 && j == 0 ? 0.02 * size : 0,
                    i == 2 && j == 2 ? 0.02 * size : 0);
            }

            Label label = (Label)border.Content;
            label.FontSize = size * 0.1;
        }

        ((RoundRectangle)GridBorder.StrokeShape).CornerRadius = new CornerRadius(0.023 * size);
    }

    private void PlayAgainButton_Clicked(object sender, EventArgs e)
    {
        ((GameModel)BindingContext).Grid.ResetGrid();
        ((GameModel)BindingContext).GameInfo = "New Game Started...";
        _logic.SwapOrder();
        _logic.RunGame();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {

        if (!query.ContainsKey("includeComputer") || !query.ContainsKey("name1") || !query.ContainsKey("name2"))
            throw new ArgumentException("Game Page was not passed the parameters: includeComputer, name1, name2");

        _useComputer = bool.Parse((string)query["includeComputer"]);
        _name1 = Uri.UnescapeDataString((string)query["name1"]);
        _name2 = Uri.UnescapeDataString((string)query["name2"]);
    }
}