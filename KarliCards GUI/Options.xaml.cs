using System.IO;
using System.Windows;
using System.Xml.Serialization;

namespace KarliCards_GUI;

public partial class Options: Window {
    private GameOptions _gameOptions;

    public Options() {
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

        InitializeComponent();
    }

    private void DumbAIRadioButton_OnChecked(object sender, RoutedEventArgs e) {
        _gameOptions.ComputerSkill = ComputerSkillLevel.Dumb;
    }

    private void GoodAIRadioButton_OnChecked(object sender, RoutedEventArgs e) {
        _gameOptions.ComputerSkill = ComputerSkillLevel.Good;
    }

    private void CheatingAIRadioButton_OnChecked(object sender, RoutedEventArgs e) {
        _gameOptions.ComputerSkill = ComputerSkillLevel.Cheats;
    }
}
