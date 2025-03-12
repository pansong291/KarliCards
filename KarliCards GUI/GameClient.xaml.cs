using System.Windows;
using System.Windows.Input;

namespace KarliCards_GUI;

public partial class GameClient: Window {
    public GameClient() {
        InitializeComponent();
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
