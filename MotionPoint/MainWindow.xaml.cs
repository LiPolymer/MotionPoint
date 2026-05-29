using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace MotionPoint;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow {
    public MainWindow() {
        ViewModel = new MainWindowViewModel(this);
        InitializeComponent();
    }

    public MainWindowViewModel ViewModel { get; set; }
    
    void OnWindowLoaded(object sender,RoutedEventArgs e) {
        ViewModel.StartHeartbeat();
        if (!File.Exists("./data/.mp4")) return;
        Player.Source = new Uri(Path.GetFullPath("./data/.mp4"));
        ViewModel.NotificationCentral = "PRESS PLAY TO START";
    }
    void OnKeyPressed(object sender,KeyEventArgs e) {

    }
    void LoadFile(object sender,RoutedEventArgs e) {
        OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog {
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
    }
    void AddNode(object sender,RoutedEventArgs e) {
        ViewModel.Meta.MotionKeyNodes.Add(new MotionKeyNode {
            Location = Player.Position
        });
    }
    void NodeSelected(object sender,RoutedEventArgs e) {
        MotionKeyNode mkn = (MotionKeyNode)((ListBox)sender).SelectedItem;
        Player.Position = mkn.Location;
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
}