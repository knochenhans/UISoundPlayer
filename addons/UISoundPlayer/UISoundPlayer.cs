using Godot;
using static Logger;


public partial class UISoundPlayer : Node
{
    [Export] public UISoundResource UISoundResource;

    private AudioStreamPlayer AudioStreamPlayer => GetNode<AudioStreamPlayer>("AudioStreamPlayer");
    public static UISoundPlayer Instance { get; private set; }

    public override void _EnterTree()
    {
        // Singleton setup
        if (Instance != null && Instance != this)
        {
            LogError("Duplicate UISoundPlayer instance detected, destroying the new one.", "UISoundPlayer", LogTypeEnum.Audio);
            QueueFree();
            return;
        }

        Instance = this;
    }

    public void PlaySound(string soundName)
    {
        if (UISoundResource == null || !UISoundResource.Sounds.TryGetValue(soundName, out AudioStream sound))
        {
            LogWarning($"Sound '{soundName}' not found in UISoundResource.", "UISoundPlayer", LogTypeEnum.Audio);
            return;
        }

        if (sound != null)
        {
            AudioStreamPlayer.Stream = sound;
            AudioStreamPlayer.Play();
        }
        else
        {
            LogWarning($"AudioStream for '{soundName}' is null.", "UISoundPlayer", LogTypeEnum.Audio);
        }
    }
}
