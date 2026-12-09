using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace KorgPaMidiStudio;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<TrackModel> _tracks = new();
    private string _currentFile = "";
    private string _mode = "DAW Extended Mode";
    public MainWindow()
    {
        InitializeComponent();
        TrackList.ItemsSource = _tracks;
        LoadMode(_mode);
    }

    private void ModeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || ModeBox.SelectedItem is not ComboBoxItem item) return;
        _mode = item.Content?.ToString() ?? "DAW Extended Mode";
        LoadMode(_mode);
    }

    private void LoadMode(string mode)
    {
        _tracks.Clear();
        if (mode == "Style Mode")
        {
            string[] names = ["Drum", "Percussion", "Bass", "Acc 1", "Acc 2", "Acc 3", "Acc 4", "Acc 5"];
            for (int i = 0; i < names.Length; i++) _tracks.Add(new TrackModel { Number = i + 9, Name = names[i], Role = "KORG Style Track" });
            ModeDescription.Text = "8 Style tracks — KORG track numbers 9–16";
        }
        else if (mode == "MIDI Song Mode")
        {
            for (int i = 1; i <= 16; i++) _tracks.Add(new TrackModel { Number = i, Name = $"MIDI {i:00}", Role = "KORG MIDI Song Track" });
            ModeDescription.Text = "16 MIDI Song tracks — KORG track numbers 1–16";
        }
        else
        {
            for (int i = 1; i <= 64; i++) _tracks.Add(new TrackModel { Number = i, Name = $"MIDI Track {i:00}", Role = "Internal DAW Track" });
            ModeDescription.Text = "64 internal MIDI tracks — route to KORG Song/Style outputs";
        }
        DrawArrangement();
        StatusText.Text = $"  |  {_tracks.Count} tracks loaded";
    }

    private void DrawArrangement()
    {
        ArrangeCanvas.Children.Clear();
        var ruler = new Grid { Height = 34, Background = new SolidColorBrush(Color.FromRgb(37, 44, 54)) };
        for (int bar = 1; bar <= 32; bar++)
        {
            ruler.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
            var label = new TextBlock { Text = bar.ToString(), Foreground = Brushes.LightGray, Margin = new Thickness(5, 8, 0, 0) };
            Grid.SetColumn(label, bar - 1); ruler.Children.Add(label);
            var line = new Border { BorderBrush = new SolidColorBrush(Color.FromRgb(65, 75, 88)), BorderThickness = new Thickness(1, 0, 0, 0) };
            Grid.SetColumn(line, bar - 1); ruler.Children.Add(line);
        }
        ArrangeCanvas.Children.Add(ruler);
        foreach (var track in _tracks)
        {
            var row = new Grid { Height = 38, Background = new SolidColorBrush(track.Number % 2 == 0 ? Color.FromRgb(31, 37, 46) : Color.FromRgb(27, 32, 40)) };
            for (int bar = 0; bar <= 32; bar++) row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
            for (int bar = 0; bar <= 32; bar++)
            {
                var line = new Border { BorderBrush = new SolidColorBrush(Color.FromRgb(47, 56, 68)), BorderThickness = new Thickness(1, 0, 0, 0) };
                Grid.SetColumn(line, bar); row.Children.Add(line);
            }
            if (track.Number == 1)
            {
                var clip = new Border { Background = new SolidColorBrush(Color.FromRgb(39, 111, 145)), CornerRadius = new CornerRadius(3), Margin = new Thickness(3, 5, 3, 5) };
                Grid.SetColumn(clip, 0); Grid.SetColumnSpan(clip, 4); row.Children.Add(clip);
            }
            ArrangeCanvas.Children.Add(row);
        }
    }

    private void AddTrack_Click(object sender, RoutedEventArgs e)
    {
        if (_mode == "Style Mode" && _tracks.Count >= 8 || _mode == "MIDI Song Mode" && _tracks.Count >= 16 || _tracks.Count >= 64)
        { MessageBox.Show("Track limit for this mode has been reached.", "KORG PA MIDI Studio"); return; }
        int next = _mode == "Style Mode" ? _tracks.Count + 9 : _tracks.Count + 1;
        _tracks.Add(new TrackModel { Number = next, Name = $"MIDI Track {next:00}", Role = _mode });
        DrawArrangement();
    }

    private void TrackList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TrackList.SelectedItem is TrackModel track) SelectedTrackText.Text = $"  |  Track {track.Number}: {track.Name}  |  {track.Routing}";
    }

    private void NewProject_Click(object sender, RoutedEventArgs e)
    {
        _currentFile = ""; ModeBox.SelectedIndex = 2; TempoBox.Text = "120";
        StatusText.Text = "  |  New project created";
    }
    private void SaveProject_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "KORG PA MIDI Studio Project (*.kpms)|*.kpms", FileName = "MyProject.kpms" };
        if (dialog.ShowDialog() != true) return;
        var project = new ProjectDocument { ProjectName = Path.GetFileNameWithoutExtension(dialog.FileName), Mode = _mode, Tempo = int.TryParse(TempoBox.Text, out int t) ? t : 120, Tracks = _tracks.ToList() };
        File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(project, new JsonSerializerOptions { WriteIndented = true }));
        _currentFile = dialog.FileName; StatusText.Text = "  |  Project saved";
    }
    private void OpenProject_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "KORG PA MIDI Studio Project (*.kpms)|*.kpms" };
        if (dialog.ShowDialog() != true) return;
        try
        {
            var project = JsonSerializer.Deserialize<ProjectDocument>(File.ReadAllText(dialog.FileName));
            if (project is null) throw new InvalidDataException("Invalid project file.");
            _mode = project.Mode; ModeBox.SelectedIndex = _mode switch { "Style Mode" => 0, "MIDI Song Mode" => 1, _ => 2 };
            _tracks.Clear(); foreach (var track in project.Tracks) _tracks.Add(track);
            TempoBox.Text = project.Tempo.ToString(); DrawArrangement(); _currentFile = dialog.FileName;
            StatusText.Text = "  |  Project opened";
        }
        catch (Exception ex) { MessageBox.Show($"Could not open project: {ex.Message}"); }
    }
    private void Play_Click(object sender, RoutedEventArgs e) { TransportStatus.Text = "Playback engine not yet connected"; }
    private void Stop_Click(object sender, RoutedEventArgs e) { TransportStatus.Text = "Stopped"; }
    private void Record_Click(object sender, RoutedEventArgs e) { TransportStatus.Text = "Recording engine not yet connected"; }
    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}
