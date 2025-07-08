using Godot;
using System;

public partial class AIController : Node
{
	private Ship? _playerShip;
	private Ship? _ship;

	public override void _Process(double delta)
	{
		if (_ship != null)
		{
			if (_playerShip != null)
			{
				_ship.MoveTarget = _playerShip.GlobalPosition;
				_ship.SetThrottle(1.0f);
			}
			else
			{
				_ship.SetThrottle(0.0f);
			}
		}
	}


	public override void _Ready()
	{
		_playerShip = GetTree().GetFirstNodeInGroup("player") as Ship;
		_ship = GetParent<Ship>();
	}
}
