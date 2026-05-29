using CommunityToolkit.Mvvm.ComponentModel;

namespace MotionPoint;

public partial class MainWindowViewModel: ObservableObject {
    public MainWindowViewModel(MainWindow mw) {
        _mainWindow = mw;
        Meta = MotionPointMeta.Load();
    }

    readonly MainWindow _mainWindow;

    public void StartHeartbeat() {
        new Thread(() => {
            while (true) {
                _mainWindow.Dispatcher.Invoke(Heartbeat);
                Thread.Sleep(100);
            }
            // ReSharper disable once FunctionNeverReturns
        }).Start();
    }
    
    void Heartbeat() {
        if (!_mainWindow.IsUserSeeking
            && VideoProgress != _mainWindow.Player.Position) {
            VideoProgress = _mainWindow.Player.Position;
        }
        if (_mainWindow.Player.NaturalDuration.HasTimeSpan) {
            var duration = _mainWindow.Player.NaturalDuration.TimeSpan;
            if (VideoDuration != duration) {
                VideoDuration = duration;
            }
        }
    }

    [ObservableProperty] 
    MotionPointMeta _meta;
    
    [ObservableProperty] 
    bool _isVideoPlaying;
    
    [ObservableProperty] 
    string _videoProgressString = "";
    
    [ObservableProperty] 
    TimeSpan _videoProgress = TimeSpan.Zero;

    [ObservableProperty] 
    bool _isVideoNotLoaded = true;
    
    [ObservableProperty] 
    string _notificationCentral = "VIDEO NOT LOADED";

    [ObservableProperty]
    TimeSpan _videoDuration = TimeSpan.Zero;

    [ObservableProperty]
    double _videoProgressMilliseconds;

    [ObservableProperty]
    double _videoDurationMilliseconds;

    partial void OnVideoProgressChanged(TimeSpan value) {
        VideoProgressMilliseconds = value.TotalMilliseconds;
    }

    partial void OnVideoDurationChanged(TimeSpan value) {
        VideoDurationMilliseconds = value.TotalMilliseconds;
    }
}