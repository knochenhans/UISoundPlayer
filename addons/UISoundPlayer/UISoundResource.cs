using Godot;
using Godot.Collections;

[GlobalClass]
public partial class UISoundResource : Resource
{
    [Export] public Dictionary<string, AudioStream> Sounds = [];
}
