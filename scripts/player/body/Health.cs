using Godot;
using static System.Net.Mime.MediaTypeNames;
using System;

public partial class Health : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<TextureProgressBar>("ShieldBar").Value = 100;
		GetNode<TextureProgressBar>("ArmourBar").Value = 100;
		GetNode<AnimatedSprite2D>("HeartBar").SetFrame(0);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
