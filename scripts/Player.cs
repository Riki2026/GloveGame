using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;

	public Glove LeftGlove;
	public Glove RightGlove;

	[Export]
	public Node2D GloveHolder { get; set; }

	public override void _Ready()
	{
		PackedScene leftG = GD.Load<PackedScene>("res://scenes/left_glove.tscn");
		PackedScene rightG = GD.Load<PackedScene>("res://scenes/right_glove.tscn");

		LeftGlove = leftG.Instantiate<Glove>();
		RightGlove = rightG.Instantiate<Glove>();

		LeftGlove.Player = this;
		RightGlove.Player = this;
	}

	public override void _Process(double delta)
	{
		HandleMovement(delta);
		HandleGloves();
		GloveHolderFollowsMouse(delta);
	}


	public void HandleMovement(double delta)
	{
		Vector2 velocity = Velocity;
		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Y = direction.Y * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Y = Mathf.MoveToward(Velocity.Y, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	public void HandleGloves()
	{
		// if (Input.IsActionJustPressed("left_glove_shoot") && !LeftGlove.IsEjected)
		// {
		// 	GD.Print("Left glove is shot out!");
		// 	LeftGlove.Eject();
		// }

		// if (Input.IsActionJustPressed("right_glove_shoot") && !RightGlove.IsEjected)
		// {
		// 	GD.Print("Right glove is shot out!");
		// 	RightGlove.Eject();
		// }

		// if (Input.IsActionJustPressed("left_glove_dock") && LeftGlove.IsEjected)
		// {
		// 	GD.Print("Left glove is docking!");
		// 	LeftGlove.Dock();
		// }

		// if (Input.IsActionJustPressed("right_glove_dock") && RightGlove.IsEjected)
		// {
		// 	GD.Print("Right glove is docking!");
		// 	RightGlove.Dock();
		// }

		if (Input.IsActionJustPressed("left_glove_shoot"))
		{
			if (LeftGlove.IsEjected)
			{
				GD.Print("Left glove is docking!");
				LeftGlove.Dock();
			}
			else
			{
				GD.Print("Left glove is ejected!");
				LeftGlove.Eject();
			}
		}

		if (Input.IsActionJustPressed("right_glove_shoot"))
		{
			if (RightGlove.IsEjected)
			{
				GD.Print("Right glove is docking!");
				RightGlove.Dock();
			}
			else
			{
				GD.Print("Right glove is ejected!");
				RightGlove.Eject();
			}
		}
	}

	public void GloveHolderFollowsMouse(double delta)
	{
		GloveHolder.GlobalPosition = GetViewport().GetMousePosition();
	}
}
