using Godot;
using System.Threading.Tasks;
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
			if (this.Name == Player.Instance.equippedWeapon)
			{
				var stlaserScene = GD.Load<PackedScene>("res://scenes/projectiles/ST-laser.tscn");
				Node2D stlaser = (Node2D)stlaserScene.Instantiate();
				//this.AddChild(stlaser);
				//GetNode<Node2D>("laser").TopLevel = true;
				stlaser.GlobalPosition = GetNode<Marker2D>("Barrel").GlobalPosition;
				stlaser.GlobalRotation = GetNode<Marker2D>("Barrel").GlobalRotation;
				GetNode<Marker2D>("Barrel").AddChild(stlaser);
				await WeaponCooldown();
			}
		}
	}
	public async Task WeaponCooldown()
	{
		await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
	}

	private void _ChangeWeapon(string weapon)
	{
		if (weapon == this.Name)
		{
			Show();
			this.Position = _player.Position + new Godot.Vector2(116, 4);
			Player.Instance.equippedWeapon = this.Name;
		} else
		{
			Hide();
		}
	}
}
