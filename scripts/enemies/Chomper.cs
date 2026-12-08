using System;
using Godot;

public partial class Chomper : CharacterBody2D
{
	int health = 100;
	int damage = 100;
	int speed = 1010;
	public void TakeDamage(int damage)
	{
        health -= damage;
        if (health <= 0)
        {
            GD.Print($"Chomper died at {health} health.");
            QueueFree();
        }
    }
	public void BasicDeath()
	{
	}
    public override void _PhysicsProcess(double delta)
    {
		var direction = GlobalPosition.DirectionTo(GetParent().GetNode<Node2D>("Player/Body").GlobalPosition);
		Velocity = direction * speed;
		MoveAndSlide();
    }
}
