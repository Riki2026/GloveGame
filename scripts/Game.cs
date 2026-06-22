using Godot;
using System;

public partial class Game : Node2D
{
	private static Game _instance = null;
	public static Game Instance => _instance;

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
	public Node2D ProjectileHolder { get; set; }

	[Export]
	public Node2D GloveSlots { get; set; }

	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
		GloveSlotsFollowCursor(delta);
	}


	public void GloveSlotsFollowCursor(double delta)
	{
		GloveSlots.GlobalPosition = GetGlobalMousePosition();
	}
}
