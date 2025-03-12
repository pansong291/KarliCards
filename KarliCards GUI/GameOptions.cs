using System.Collections.ObjectModel;
using System.ComponentModel;

namespace KarliCards_GUI;

[Serializable]
public class GameOptions: INotifyPropertyChanged {
    private ObservableCollection<string> _playerNames = new();
    private bool _playAgainstComputer = true;
    private int _numberOfPlayers = 2;
    private ComputerSkillLevel _computerSkill = ComputerSkillLevel.Dumb;

    public List<string> SelectedPlayers { get; set; } = new();

    public ObservableCollection<string> PlayerNames {
        get => _playerNames;
        set {
            _playerNames = value;
            OnPropertyChanged(nameof(PlayerNames));
        }
    }

    public bool PlayAgainstComputer {
        get => _playAgainstComputer;
        set {
            _playAgainstComputer = value;
            OnPropertyChanged(nameof(PlayAgainstComputer));
        }
    }

    public int NumberOfPlayers {
        get => _numberOfPlayers;
        set {
            _numberOfPlayers = value;
            OnPropertyChanged(nameof(NumberOfPlayers));
        }
    }

    public ComputerSkillLevel ComputerSkill {
        get => _computerSkill;
        set {
            _computerSkill = value;
            OnPropertyChanged(nameof(ComputerSkill));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public void AddPlayer(string playerName) {
        if (_playerNames.Contains(playerName)) return;
        _playerNames.Add(playerName);
        OnPropertyChanged(nameof(PlayerNames));
    }
}

[Serializable]
public enum ComputerSkillLevel {
    Dumb,
    Good,
    Cheats
}
