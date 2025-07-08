using Godot;
using System;

public partial class PlayerController : Node
{
	const float MAX_THROTTLE_DISTANCE = 5.0f;

	[Export]
	required public Ship Ship;

	private Camera3D? _camera3D;

	public override void _Process(double delta)
	{
		if (_camera3D != null)
		{
			Vector2 mousePosition = GetViewport().GetMousePosition();
			Plane plane = new Plane(Vector3.Up, 0);
			Vector3? planeIntersection = plane.IntersectsRay(_camera3D.ProjectRayOrigin(mousePosition), _camera3D.ProjectRayNormal(mousePosition));

			if (planeIntersection != null)
			{
				Vector3 newMoveTargetBase = planeIntersection.Value;
				Ship.MoveTarget = new Vector3(newMoveTargetBase.X, 0, newMoveTargetBase.Z);

				float shipDistanceToTarget = Ship.GlobalPosition.DistanceTo(Ship.MoveTarget);

				if (shipDistanceToTarget < 2.0f)
				{
					Ship.SetBraking(true);
				}
				else
				{
					float newThrottle = Mathf.Lerp(0.0f, 1.0f, shipDistanceToTarget / MAX_THROTTLE_DISTANCE);

					Ship.SetBraking(false);
					Ship.SetThrottle(newThrottle);
				}
			}

			if (Input.IsActionPressed("brake"))
			{
				Ship.SetBraking(true);
			}
		}
	}

	public override void _Ready()
	{
		_camera3D = GetViewport().GetCamera3D();
	}
}
