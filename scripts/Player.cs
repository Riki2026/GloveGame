using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;

	public Glove LeftGlove;
	public Glove RightGlove;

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
		if (Input.IsActionJustPressed("select_left_glove"))
		{
			EventManager.EmitGloveSelectChanged(LeftGlove);
		}

		if (Input.IsActionJustPressed("select_right_glove"))
		{
			EventManager.EmitGloveSelectChanged(RightGlove);
		}
	}
}
