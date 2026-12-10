using Godot;
using System;

public partial class Player : Node2D
{
	int totalHealth = 600;
	public int shield = 500;
	public int armour = 10;
	public int health = 3;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<Label>("Body/Equipped/CurrentlyEquipped").Text = "Hand";
		GetNode<TextureProgressBar>("Body/Health/ShieldBar").Value = shield / 5;
		GetNode<TextureProgressBar>("Body/Health/ArmourBar").Value = armour * 10;
		GetNode<AnimatedSprite2D>("Body/Health/HeartBar").Frame = health;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		GetNode<TextureProgressBar>("Body/Health/ShieldBar").Value = shield / 5;
		GetNode<TextureProgressBar>("Body/Health/ArmourBar").Value = armour * 10;
		GetNode<AnimatedSprite2D>("Body/Health/HeartBar").Frame = health;
	}
	public void Hurt(int damage)
	{
		GD.Print("Hurt!");
		totalHealth -= damage;
		if (totalHealth > 100)
		{
			shield = totalHealth - 100;
		} else
		{
			shield = 0;
		}
		if (totalHealth > 0 & totalHealth <= 100)
		{
			armour = totalHealth;
		} else if (totalHealth < 0) {
			health -= 1;
		}
	}
}
