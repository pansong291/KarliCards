using System.ComponentModel;

namespace KarliCards_GUI;

[Serializable]
public class GameOptions: INotifyPropertyChanged {
    private bool _playAgainstComputer = true;
    private int _numberOfPlayers = 2;
    private ComputerSkillLevel _computerSkill = ComputerSkillLevel.Dumb;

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
}

[Serializable]
public enum ComputerSkillLevel {
    Dumb,
    Good,
    Cheats
}
