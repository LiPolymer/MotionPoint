using System.IO;
using System.Windows;
using System.Windows.Input;

namespace MotionPoint;

public partial class ActingWindow : Window {
    public ActingWindow(MotionPointMeta meta) {
        _meta = meta;
        InitializeComponent();
        _mkn = meta.MotionKeyNodes.ToList();
        Player.Source = new Uri(Path.GetFullPath("./data/.mp4"));
        Closed += (_,_) => {
            _isPlayerHeartEnabled = false;
        };
        new Thread(() => {
            while (_isPlayerHeartEnabled) {
                Dispatcher.Invoke(Heartbeat);
                Thread.Sleep(10);
            }
            Dispatcher.Invoke(Player.Stop);
        }).Start();
    }
    
    void OnKeyPressed(object sender,KeyEventArgs e) {
        if (!e.IsDown) return;
        if (e.Key == Key.Escape) {
            Close();
        }
        else if (e.Key == Key.Up | e.Key == Key.PageUp) {
            if (_targetNode <= 1) return;
            _targetNode--;
            Player.Position = _mkn[_targetNode-1].Location;
        } else if (e.Key == Key.Down | e.Key == Key.PageDown) {
            if (_targetNode >= _mkn.Count - 1) return;
            _targetNode++;
        }
    }


    void Heartbeat() {
        TimeSpan playerProgress = Player.Position;
        TimeSpan targetPosition = _mkn[_targetNode].Location;
        double delta = double.Abs((playerProgress - targetPosition).TotalMilliseconds);
        if (delta <= NearRangeSize) {
            StatLabel.Text = $"T{_targetNode}/δ{delta}/REACHED";
            Player.Pause();
        } else {
            StatLabel.Text = $"T{_targetNode}/δ{delta}/PLAYING";
            Player.Play();
        }
    }

    const double NearRangeSize = 20;
    bool _isPlayerHeartEnabled = true;
    int _targetNode;
    readonly List<MotionKeyNode> _mkn;
    MotionPointMeta _meta;
}