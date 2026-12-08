using Godot;
using System;

public partial class Chomper : CharacterBody2D
{
	int health = 100;
	public void TakeDamage(int damage)
	{
		health -= damage;
	}
}
