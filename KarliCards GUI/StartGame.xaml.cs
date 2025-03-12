using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;

namespace KarliCards_GUI;

public partial class StartGame: Window {
    private GameOptions _gameOptions;

    public StartGame() {
        if (_gameOptions == null) {
            if (File.Exists("GameOptions.xml")) {
                using (var stream = File.OpenRead("GameOptions.xml")) {
                    var serializer = new XmlSerializer(typeof(GameOptions));
                    _gameOptions = serializer.Deserialize(stream) as GameOptions;
                }
            } else {
                _gameOptions = new GameOptions();
            }
        }

        DataContext = _gameOptions;
        InitializeComponent();

        playerNamesListBox.SelectionMode =
            _gameOptions.PlayAgainstComputer ? SelectionMode.Single : SelectionMode.Extended;
    }

    private void PlayerNamesListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e) {
        okButton.IsEnabled = playerNamesListBox.SelectedItems.Count ==
                             (_gameOptions.PlayAgainstComputer ? 1 : _gameOptions.NumberOfPlayers);
    }

    private void AddNewPlayerButton_OnClick(object sender, RoutedEventArgs e) {
        if (!string.IsNullOrWhiteSpace(newPlayerTextBox.Text))
            _gameOptions.AddPlayer(newPlayerTextBox.Text);
        newPlayerTextBox.Text = string.Empty;
    }

    private void OkButton_OnClick(object sender, RoutedEventArgs e) {
        foreach (string item in playerNamesListBox.SelectedItems) {
            _gameOptions.SelectedPlayers.Add(item);
        }
        using (var stream = File.Open("GameOptions.xml", FileMode.Create)) {
            var serializer = new XmlSerializer(typeof(GameOptions));
            serializer.Serialize(stream, _gameOptions);
        }

        Close();
    }

    private void CancelButton_OnClick(object sender, RoutedEventArgs e) {
        _gameOptions = null;
        Close();
    }
}
