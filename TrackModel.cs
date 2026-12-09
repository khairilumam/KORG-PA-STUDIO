using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace KorgPaMidiStudio;

public sealed class TrackModel : INotifyPropertyChanged
{
    private bool _mute, _solo, _recordArm;
    public int Number { get; set; }
    public string Name { get; set; } = "MIDI Track";
    public string Role { get; set; } = "MIDI";
    public bool Mute { get => _mute; set { _mute = value; OnPropertyChanged(); } }
    public bool Solo { get => _solo; set { _solo = value; OnPropertyChanged(); } }
    public bool RecordArm { get => _recordArm; set { _recordArm = value; OnPropertyChanged(); } }
    public string Routing { get; set; } = "Ch. 1";
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public sealed class ProjectDocument
{
    public string ProjectName { get; set; } = "Untitled Project";
    public string Mode { get; set; } = "DAW Extended";
    public int Tempo { get; set; } = 120;
    public int Numerator { get; set; } = 4;
    public int Denominator { get; set; } = 4;
    public List<TrackModel> Tracks { get; set; } = new();
}
