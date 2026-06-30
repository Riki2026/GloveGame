using Godot;
using System;
using System.Collections.Generic;

public partial class AudioManager : Node
{
	private static AudioManager _instance = null;
	public static AudioManager Instance => _instance;

	public override void _EnterTree()
	{
		if (_instance == null)
		{
			_instance = this;
		}
		else
		{
			QueueFree();
		}
	}



	[Export]
	private PackedScene _audioPlayerScene;

	private Dictionary<string, AudioStream> soundLibrary = [];


	public override void _Ready()
	{
		LoadAudiotracks();
	}

	public void PlayLocalSound(string soundName, Vector2 pos)
	{
		if (!soundLibrary.TryGetValue(soundName, out AudioStream stream))
		{
			GD.PrintErr($"No audio named: '{soundName}' was found!");
			return;
		}

		Node2D parent = GetTree().CurrentScene as Node2D;
		PlaySoundHelper(stream, pos, parent);

	}

	public void PlayFollowSound(string soundName, Node2D node)
	{
		if (!soundLibrary.TryGetValue(soundName, out AudioStream stream))
		{
			GD.PrintErr($"No audio named: '{soundName}' was found!");
			return;
		}

		Node2D parent = node.GetNode<Node2D>("Sounds");
		PlaySoundHelper(stream, node.GlobalPosition, parent);
	}

	public void PlaySoundHelper(AudioStream stream, Vector2 pos, Node2D parent)
	{
		var player = _audioPlayerScene.Instantiate<AudioStreamPlayer2D>();

		player.Stream = stream;
		player.GlobalPosition = pos;

		parent.AddChild(player);
		player.Play();

		player.Finished += player.QueueFree;
	}

	public void LoadAudiotracks()
	{

	}
}
