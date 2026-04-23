using Godot;
using System;

public partial class travelerCS : CharacterBody2D
{
	public float Speed = 200f;

	// ✅ ADDED: remember last direction
	private Vector2 lastDirection = Vector2.Down;

	// ✅ ADDED: attack scene reference
	private PackedScene attackScene;

	public override void _Ready()
	{
		// ✅ ADDED: load attack scene
		attackScene = GD.Load<PackedScene>("res://travelerFolder/travelerAttackTSCN.tscn");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 direction = Vector2.Zero;
		var animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		// INPUT
		if (Input.IsKeyPressed(Key.W))
		{
			direction.Y -= 1;
			animatedSprite2D.Animation = "up";
		}
		if (Input.IsKeyPressed(Key.S))
		{
			direction.Y += 1;
			animatedSprite2D.Animation = "down";
		}
		if (Input.IsKeyPressed(Key.A))
		{
			direction.X -= 1;
			animatedSprite2D.Animation = "left";
		}
		if (Input.IsKeyPressed(Key.D))
		{
			direction.X += 1;
			animatedSprite2D.Animation = "right";
		}

		// ANIMATION
		if (direction != Vector2.Zero)
		{
			animatedSprite2D.Play();
			direction = direction.Normalized();

			// ✅ ADDED: save last direction
			lastDirection = direction;
		}
		else
		{
			animatedSprite2D.Stop();
		}

		// ✅ ADDED: attack input
		if (Input.IsKeyPressed(Key.Space))
		{
			SpawnAttack();
		}

		// PHYSICS MOVEMENT
		Velocity = direction * Speed;
		MoveAndSlide();
	}

	// ✅ ADDED: spawn attack
	private void SpawnAttack()
	{
		var attack = attackScene.Instantiate<TravelerAttackCS>();

		attack.GlobalPosition = GlobalPosition;
		attack.StartAttack(lastDirection);

		GetParent().AddChild(attack);
	}
}
