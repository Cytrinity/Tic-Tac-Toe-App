using TicTacToe.Models;

namespace TicTacToe.Views;

public partial class SelectionPage : ContentPage
{
    private bool _includeComputer;
    public SelectionPage()
	{
		InitializeComponent();

        BindingContext = new SelectionModel();
	}

    private void PlayerVsPlayer_Clicked(object sender, EventArgs e)
    {
        var model = (SelectionModel)BindingContext;

        model.FirstPlayerVisibility = true;
        model.SecondPlayerVisibility = true;
        model.FirstPlayerText = string.Empty;
        model.SecondPlayerText = string.Empty;
        model.FirstPlayerPlaceholder = "First Player Name...";
        model.SecondPlayerPlaceholder = "Second Player Name...";
        model.StartGameButtonVisibility = true;
        _includeComputer = false;
    }

    private void PlayerVsComputer_Clicked(object sender, EventArgs e)
    {
        var model = (SelectionModel)BindingContext;

        model.FirstPlayerVisibility = true;
        model.SecondPlayerVisibility = true;
        model.FirstPlayerText = string.Empty;
        model.SecondPlayerText = string.Empty;
        model.FirstPlayerPlaceholder = "Player Name...";
        model.SecondPlayerPlaceholder = "Computer Name...";
        model.StartGameButtonVisibility = true;
        _includeComputer = true;
    }

    private async void StartGame_Clicked(object sender, EventArgs e)
    {
        var model = (SelectionModel)BindingContext;

        string name1 = !string.IsNullOrEmpty(model.FirstPlayerText) ? model.FirstPlayerText : "Player 1";
        string name2 = !string.IsNullOrEmpty(model.SecondPlayerText) ? model.SecondPlayerText : "Player 2";
        await Shell.Current.GoToAsync($"{nameof(GamePage)}?includeComputer={_includeComputer}&name1={Uri.EscapeDataString(name1)}&name2={Uri.EscapeDataString(name2)}");
    }
}