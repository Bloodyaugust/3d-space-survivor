using Godot;
using System;

public partial class PlayerController : Node
{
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
				GD.Print("Ship.MoveTarget: ", Ship.MoveTarget);
			}
		}
	}

	public override void _Ready()
	{
		_camera3D = GetViewport().GetCamera3D();
	}
}
