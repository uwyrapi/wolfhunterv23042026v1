using Godot;
using System;

public partial class TravelerAttackCS : Area2D
{
	public int Damage = 20;

	private AnimatedSprite2D down;
	private AnimatedSprite2D up;
	private AnimatedSprite2D left;
	private AnimatedSprite2D right;

	public override void _Ready()
	{
		down = GetNode<AnimatedSprite2D>("attackAnimDOWNNode");
		up = GetNode<AnimatedSprite2D>("attackAnimUPNode");
		left = GetNode<AnimatedSprite2D>("attackAnimLEFTNode");
		right = GetNode<AnimatedSprite2D>("attackAnimRIGHTNode");

		BodyEntered += OnBodyEntered;
	}

	public void StartAttack(Vector2 direction)
	{
		// Hide all first
		down.Hide(); up.Hide(); left.Hide(); right.Hide();

		// Choose animation
		if (Mathf.Abs(direction.X) > Mathf.Abs(direction.Y))
		{
			if (direction.X > 0)
			{
				right.Show(); right.Play();
			}
			else
			{
				left.Show(); left.Play();
			}
		}
		else
		{
			if (direction.Y > 0)
			{
				down.Show(); down.Play();
			}
			else
			{
				up.Show(); up.Play();
			}
		}

		// Position in front of player
		Position = direction.Normalized() * 40;

		// Auto delete after 1 second
		GetTree().CreateTimer(1.0f).Timeout += () => QueueFree();
	}

	private void OnBodyEntered(Node body)
	{
		if (body.Name == "travelerNode")
			return;

		if (body.HasMethod("TakeDamage"))
		{
			body.Call("TakeDamage", Damage);
		}
	}
}
