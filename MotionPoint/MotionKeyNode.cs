using CommunityToolkit.Mvvm.ComponentModel;

namespace MotionPoint;

public partial class MotionKeyNode: ObservableObject {
    [ObservableProperty] 
    TimeSpan _location = TimeSpan.Zero;
}