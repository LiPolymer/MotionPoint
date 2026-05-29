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
        if (VideoProgress != _mainWindow.Player.Position) {
            VideoProgress = _mainWindow.Player.Position;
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
}