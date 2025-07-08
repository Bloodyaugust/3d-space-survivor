using Godot;
using System;

public partial class PlayerController : Node
{
	const float MAX_THROTTLE_DISTANCE = 5.0f;


	private Ship? _ship;
	private Camera3D? _camera3D;

	public override void _Process(double delta)
	{
		if (_camera3D != null && _ship != null)
		{
			Vector2 mousePosition = GetViewport().GetMousePosition();
			Plane plane = new Plane(Vector3.Up, 0);
			Vector3? planeIntersection = plane.IntersectsRay(_camera3D.ProjectRayOrigin(mousePosition), _camera3D.ProjectRayNormal(mousePosition));

			if (planeIntersection != null)
			{
				Vector3 newMoveTargetBase = planeIntersection.Value;
				_ship.MoveTarget = new Vector3(newMoveTargetBase.X, 0, newMoveTargetBase.Z);

				float shipDistanceToTarget = _ship.GlobalPosition.DistanceTo(_ship.MoveTarget);

				if (shipDistanceToTarget < 2.0f || Input.IsActionPressed("brake"))
				{
					_ship.SetThrottle(0.0f);
				}
				else
				{
					float newThrottle = Mathf.Lerp(0.0f, 1.0f, shipDistanceToTarget / MAX_THROTTLE_DISTANCE);

					_ship.SetThrottle(newThrottle);
				}
			}
		}
	}

	public override void _Ready()
	{
		_camera3D = GetViewport().GetCamera3D();
		_ship = GetParent<Ship>();

		_ship.AddToGroup("player");
	}
}
