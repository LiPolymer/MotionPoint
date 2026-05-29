using System.Collections.ObjectModel;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MotionPoint;

public partial class MotionPointMeta: ObservableObject {
    public MotionPointMeta() {
        PropertyChanged += (_,_) => Save();
    }

    const string ConfigPath = "./data/meta.json";

    public static MotionPointMeta Load() {
        if (!File.Exists(ConfigPath)) {
            new MotionPointMeta().Save();
        }
        return JsonSerializer.Deserialize<MotionPointMeta>(File.ReadAllText(ConfigPath))!;
    }
    
    void Save() {
        if (!Directory.Exists(Path.GetDirectoryName(ConfigPath))) {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
        }
        File.WriteAllText(ConfigPath,JsonSerializer.Serialize(this,new JsonSerializerOptions {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        }));
    }
    
    ObservableCollection<MotionKeyNode> _motionKeyNodes = [];
    public ObservableCollection<MotionKeyNode> MotionKeyNodes {
        get => _motionKeyNodes;
        set {
            SetProperty(ref _motionKeyNodes,value);
            _motionKeyNodes.CollectionChanged += (_,_) => {
                OnPropertyChanged(); 
            };
        }
    }
}