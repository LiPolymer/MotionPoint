using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Microsoft.Win32;

namespace MotionPoint;

public partial class MainWindow {
    public MainWindow() {
        ViewModel = new MainWindowViewModel(this);
        InitializeComponent();
    }

    public MainWindowViewModel ViewModel { get; set; }

    internal bool IsUserSeeking;
    const double FrameStepMs = 33.33;

    void OnWindowLoaded(object sender,RoutedEventArgs e) {
        ViewModel.StartHeartbeat();
        if (!File.Exists("./data/.mp4")) return;
        Player.Source = new Uri(Path.GetFullPath("./data/.mp4"));
        ViewModel.NotificationCentral = "PRESS PLAY TO START";
        KeyframeList.Focus();
    }

    void OnKeyPressed(object sender,KeyEventArgs e) {
        if (!e.IsDown) return;
        switch (e.Key) {
            case Key.Space:
                SwitchPlayStat(sender, e);
                break;
            case Key.Left:
                FrameStepBackward(sender, e);
                break;
            case Key.Right:
                FrameStepForward(sender, e);
                break;
            case Key.A:
            case Key.Insert:
                AddNode(sender, e);
                break;
            case Key.Delete:
                DeleteSelectedNode(sender, e);
                break;
        }
    }

    void LoadFile(object sender,RoutedEventArgs e) {
        OpenFileDialog dialog = new OpenFileDialog {
            DefaultExt = ".mp4",
            Filter = "视频文件 (.mp4)|*.mp4"
        };
        bool? result = dialog.ShowDialog();
        if (result != true) return;
        if (!Directory.Exists("./data/")) {
            Directory.CreateDirectory("./data");
        }
        Player.Source = null;
        File.Copy(dialog.FileName,"./data/.mp4",true);
        Player.Source = new Uri(Path.GetFullPath("./data/.mp4"));
        ViewModel.NotificationCentral = "PRESS PLAY TO START";
    }

    void SwitchPlayStat(object sender,RoutedEventArgs e) {
        ViewModel.IsVideoPlaying = !ViewModel.IsVideoPlaying;
        ViewModel.IsVideoNotLoaded = false;
        if (ViewModel.IsVideoPlaying) {
            Player.Play();
        } else {
            Player.Pause();
        }
        e.Handled = true;
    }

    void AddNode(object sender,RoutedEventArgs e) {
        ViewModel.Meta.MotionKeyNodes.Add(new MotionKeyNode {
            Location = Player.Position
        });
        e.Handled = true;
    }

    void NodeSelected(object sender,RoutedEventArgs e) {
        if (((ListBox)sender).SelectedItem is MotionKeyNode mkn) {
            Player.Position = mkn.Location;
        }
    }

    void StartActing(object sender,RoutedEventArgs e) {
        ActingWindow aw = new ActingWindow(ViewModel.Meta);
        aw.Closed += (_,_) => {
            Show();
        };
        Hide();
        aw.Show();
    }

    void DeleteNodeClicked(object sender,RoutedEventArgs e) {
       ViewModel.Meta.MotionKeyNodes.Remove((MotionKeyNode)((Button)sender).DataContext);
    }

    void DeleteSelectedNode(object sender,RoutedEventArgs e) {
        if (KeyframeList.SelectedItem is MotionKeyNode mkn) {
            ViewModel.Meta.MotionKeyNodes.Remove(mkn);
        }
        e.Handled = true;
    }

    void FrameStepBackward(object sender,RoutedEventArgs e) {
        var newPos = Player.Position - TimeSpan.FromMilliseconds(FrameStepMs);
        Player.Position = newPos < TimeSpan.Zero ? TimeSpan.Zero : newPos;
        e.Handled = true;
    }

    void FrameStepForward(object sender,RoutedEventArgs e) {
        Player.Position += TimeSpan.FromMilliseconds(FrameStepMs);
        e.Handled = true;
    }

    void ProgressSlider_DragStarted(object sender, DragStartedEventArgs e) {
        IsUserSeeking = true;
    }

    void ProgressSlider_DragCompleted(object sender, DragCompletedEventArgs e) {
        IsUserSeeking = false;
        Player.Position = TimeSpan.FromMilliseconds(ProgressSlider.Value);
    }
}