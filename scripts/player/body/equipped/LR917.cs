using Godot;
using System;
using System.Numerics;

public partial class LR917 : AnimatedSprite2D
{
	[Export]
	private Player _player;

	[Export]
	private Equipped _equipped;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_equipped.ChangeWeaponWithArgument += _ChangeWeapon;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_equipped.GlobalRotation > 1.66 || _equipped.GlobalRotation < -1.7)
		{
			this.FlipV = true;
		}
		else
		{
			this.FlipV = false;
		}
		if (Input.IsActionPressed("Attack"))
		{
			GD.Print("Left mouse button clicked");
			GD.Print(Player.Instance.equippedWeapon);
			GD.Print(this.Name);
			if (this.Name == Player.Instance.equippedWeapon)
			{
				var stlaserScene = GD.Load<PackedScene>("res://scenes/projectiles/ST-laser.tscn");
				var stlaser = stlaserScene.Instantiate();
				AddChild(stlaser);
				Node2D laser = GetNode<Node2D>("laser");
				for (int i = 0; i < 60; i++)
				{
					//laser.Position = stlaser.Position.MoveToward(this.Position * 100, (float)(delta * 2));
					GD.Print("SHot fired");
				}
				stlaser.QueueFree();
			}
		}
	}

	private void _ChangeWeapon(string weapon)
	{
		if (weapon == this.Name)
		{
			Show();
			this.Position = _player.Position + new Godot.Vector2(172, 70);
			Player.Instance.equippedWeapon = this.Name;
		} else
		{
			Hide();
		}
	}
}
