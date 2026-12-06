using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Brim;

public sealed class TodoItem : INotifyPropertyChanged
{
    private bool _done;

    public string Text { get; set; } = "";

    public bool Done
    {
        get => _done;
        set { _done = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Done))); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

// Saved to %AppData%\Brim\settings.json. Clipboard history is never saved.
public sealed class Settings
{
    private static readonly string FilePath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Brim", "settings.json");

    public List<TodoItem> Todos { get; set; } = new();
    public List<string> Apps { get; set; } = new();
    public string? WallpaperFolder { get; set; }
    public string? LastTab { get; set; }

    // Options tab
    public string Language { get; set; } = "auto";       // auto | ko | en
    public string OpenSpeed { get; set; } = "normal";    // fast | normal | slow
    public bool ReduceMotion { get; set; }
    public bool HideInFullscreen { get; set; } = true;     // hide over full-screen / borderless apps
    public bool Clock24h { get; set; } = true;
    public bool RecordAudio { get; set; } = true;
    public bool HideFromOwnCaptures { get; set; } = true;
    public List<string> HiddenTabs { get; set; } = new();
    public List<string> OptInTabs { get; set; } = new();  // off-by-default tabs the user turned on (e.g. Windows)
    public bool AutoUpdate { get; set; } = true;

    // Apps tab groups: group names in display order, and which group each app (by path) belongs to.
    public List<string> AppGroups { get; set; } = new();
    public Dictionary<string, string> AppGroupOf { get; set; } = new();
    public string? AppsGroup { get; set; }               // selected group; null = All

    public string StatsFocus { get; set; } = "cpu";      // cpu | memory: which top-apps list Stats shows
    public int TimerMinutes { get; set; } = 5;           // Today tab timer length

    // Power tab timer (null when nothing is scheduled)
    public string? ScheduledPower { get; set; }          // shutdown | restart | sleep
    public DateTime? ScheduledAt { get; set; }

    [JsonIgnore] public static Settings Current { get; } = Load();
    [JsonIgnore] public static string Folder => Path.GetDirectoryName(FilePath)!;

    private static Settings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
        }
        catch { }
        return new Settings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(tmp, FilePath, overwrite: true);
        }
        catch { }
    }
}
