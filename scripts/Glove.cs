using Godot;
using System;
using System.Data.Common;

public partial class Glove : Node2D
{
	public enum GloveSide
	{
		LEFT,
		RIGHT
	}

	[Export]
	public GloveSide Side { get; set; }
	public bool IsEjected { get; set; } = false;
	public Player Player { get; set; }

	public override void _Ready()
	{
		EventManager.GloveSelectChanged += OnGloveSelectChanged;
	}

	public override void _ExitTree()
	{
		EventManager.GloveSelectChanged -= OnGloveSelectChanged;
	}


	public override void _Process(double delta)
	{
		TravelToNode(delta, _currentTargetNode);
	}

	public void Eject()
	{
		if (IsEjected) return;

		IsEjected = true;
		Node2D slot = null;

		switch (Side)
		{
			case GloveSide.LEFT:
				slot = Game.Instance.GloveSlots.GetNode<Node2D>("Left");
				break;
			case GloveSide.RIGHT:
				slot = Game.Instance.GloveSlots.GetNode<Node2D>("Right");
				break;
		}

		if (GetParent() is null)
		{
			Game.Instance.Projectiles.AddChild(this);
			GlobalPosition = Player.GlobalPosition;
		}
		else
		{
			Reparent(Game.Instance.Projectiles);
		}

		InitiateTravel(slot);
	}

	public void Dock()
	{
		if (!IsEjected) return;

		IsEjected = false;

		if (GetParent() is null)
		{
			Game.Instance.Projectiles.AddChild(this);
		}
		else
		{
			Reparent(Game.Instance.Projectiles);
		}

		InitiateTravel(Player);
	}

	private bool _isArrived;
	private Node2D? _currentTargetNode;
	private float _speed = 2400.0f;
	private float _smooth_speed = 100.0f;
	private Vector2 _velocity = Vector2.Zero;

	public static Action<Glove, IGloveAttachable> GloveAttahced;

	public void InitiateTravel(Node2D TargetNode)
	{
		_isArrived = false;
		_currentTargetNode = TargetNode;
	}
	public void TravelToNode(double delta, Node2D? targetNode)
	{
		if (_isArrived) return;

		if (targetNode is null) return;

		Vector2 targetPos = targetNode.GlobalPosition;

		Vector2 toTarget = targetPos - GlobalPosition;
		float distanceToTarget = toTarget.Length();

		if (distanceToTarget <= 10f)
		{
			OnArrival(targetNode);
			return;
		}

		Vector2 desiredDirection = toTarget.Normalized();

		Vector2 targetVelocity = desiredDirection * _speed;
		_velocity = _velocity.Lerp(targetVelocity, (float)delta * _smooth_speed);

		GlobalPosition += _velocity * (float)delta;
		float targetAngle = _velocity.Angle() + Mathf.Pi / 2.0f;

		if (_velocity.LengthSquared() > 1.0f)
		{
			Rotation = Mathf.LerpAngle(Rotation, targetAngle, (float)delta * _smooth_speed);
		}
	}

	private void OnArrival(Node2D targetNode)
	{
		GD.Print("Arrived");
		_currentTargetNode = null;
		_isArrived = true;
		_velocity = Vector2.Zero;

		GlobalPosition = targetNode.GlobalPosition;

		if (targetNode == Player)
		{
			Game.Instance.Projectiles.RemoveChild(this);
		}
		else
		{
			Reparent(targetNode);
		}

		Tween tween = CreateTween();
		tween.TweenProperty(this, "rotation", 0, 0.3).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Back);
	}

	public void ReturnToPlayer()
	{

	}


	// new code

	public bool IsSelected { get; private set; }

	public void OnGloveSelectChanged(Glove glove)
	{
		if (glove != this) return;

		IsSelected = !IsSelected;

		if (Side == GloveSide.LEFT)
		{
			if (IsSelected)
			{
				AudioManager.Instance.PlayLocalSound("left_glove_selected", GlobalPosition);
			}
			else
			{
				AudioManager.Instance.PlayLocalSound("left_glove_unselected", GlobalPosition);

			}
		}
		else
		{
			if (IsSelected)
			{
				AudioManager.Instance.PlayLocalSound("right_glove_selected", GlobalPosition);
			}
			else
			{
				AudioManager.Instance.PlayLocalSound("right_glove_unselected", GlobalPosition);
			}
		}

	}
}