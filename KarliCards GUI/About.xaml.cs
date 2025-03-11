using System.Windows;

namespace KarliCards_GUI;

public partial class About: Window {
    public About() {
        InitializeComponent();
    }

    private void Button_OnClick(object sender, RoutedEventArgs e) {
        Close();
    }
}
