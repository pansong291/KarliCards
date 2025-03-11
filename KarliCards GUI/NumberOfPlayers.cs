using System.Collections.ObjectModel;

namespace KarliCards_GUI;

public class NumberOfPlayers: ObservableCollection<int> {
    public NumberOfPlayers() {
        Add(2);
        Add(3);
        Add(4);
    }
}
