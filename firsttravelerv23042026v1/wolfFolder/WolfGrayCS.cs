using Godot;
using System;

public partial class WolfGrayCS : CharacterBody2D
{
	public float Speed = 170f;

	private CharacterBody2D traveler;
	private AnimatedSprite2D animatedSprite2D;

	public override void _Ready()
	{
		animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		// IMPORTANT: Change this path if needed
		traveler = GetNode<CharacterBody2D>("../travelerNode");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (traveler == null)
			return;

		Vector2 direction = traveler.GlobalPosition - GlobalPosition;

		if (direction.Length() > 0)
		{
			direction = direction.Normalized();
			animatedSprite2D.Play();

			// Animation direction
			if (Mathf.Abs(direction.X) > Mathf.Abs(direction.Y))
			{
				animatedSprite2D.Animation = direction.X < 0 ? "left" : "right";
			}
			else
			{
				animatedSprite2D.Animation = direction.Y < 0 ? "up" : "down";
			}
		}
		else
		{
			animatedSprite2D.Stop();
		}

		Velocity = direction * Speed;
		MoveAndSlide();
	}
}
