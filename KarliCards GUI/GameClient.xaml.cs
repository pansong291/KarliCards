using System.Windows;
using System.Windows.Input;
using CardLib;

namespace KarliCards_GUI;

public partial class GameClient: Window {
    public GameClient() {
        InitializeComponent();
        for (int suit = 0, px = 15; suit < 4; suit++) {
            for (int rank = 1, py = 15; rank < 14; rank++) {
                py += 30;
                var cc = new CardControl(new Card((Suit) suit, (Rank) rank)) {
                    VerticalAlignment = VerticalAlignment.Top,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(px, py, 0, 0)
                };
                contentGrid.Children.Add(cc);
            }
            px += 112;
        }
    }

    private void CommandBinding_OnCanExecute(object sender, CanExecuteRoutedEventArgs e) {
        if (e.Command == ApplicationCommands.Close) e.CanExecute = true;
        if (e.Command == ApplicationCommands.Save) e.CanExecute = false;
        e.Handled = true;
    }

    private void CommandBinding_OnExecuted(object sender, ExecutedRoutedEventArgs e) {
        if (e.Command == ApplicationCommands.Close) Close();
        e.Handled = true;
    }
}
