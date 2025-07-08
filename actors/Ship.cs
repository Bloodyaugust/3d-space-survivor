using Godot;
using System;

public partial class Ship : Node3D
{
	// The target location the ship wants to face and move toward
	public Vector3 MoveTarget;
	[Export]
	required public ShipData ShipData;

	private Curve? _accelerationCurve;
	private Curve? _speedCurve;
	// Current rotational velocity of the ship
	private Vector3 _angularVelocity;
	// Current velocity of the ship
	private Vector3 _velocity;

	public override void _Ready()
	{
		_accelerationCurve = GD.Load<Curve>("res://data/curves/acceleration.tres");
		_speedCurve = GD.Load<Curve>("res://data/curves/speed.tres");

		MoveTarget = GlobalPosition;
	}

	public override void _PhysicsProcess(double delta)
	{
		LookAndMove(delta);
	}

	private void LookAndMove(double delta)
	{
		var directionToTarget = (MoveTarget - GlobalPosition).Normalized();
		var distanceToTarget = GlobalPosition.DistanceTo(MoveTarget);

		// --- Rotation ---
		if (directionToTarget != Vector3.Zero)
		{
			var targetRotation = Transform.LookingAt(MoveTarget, Vector3.Up).Basis;
			var rotationInterpolation = GlobalTransform.Basis.GetRotationQuaternion().Slerp(targetRotation.GetRotationQuaternion(), (ShipData.AngularThrust / ShipData.Weight) * (float)delta);
			GlobalTransform = new Transform3D(new Basis(rotationInterpolation), GlobalPosition);
		}

		// --- Movement ---
		if (distanceToTarget > 0.5f) // Stop if close enough
		{
			// Use curves to determine speed and acceleration factors
			var maxSpeed = _speedCurve?.Sample(ShipData.Thrust) ?? 1.0f;
			var accelerationFactor = _accelerationCurve?.Sample(ShipData.Thrust) ?? 1.0f;

			var acceleration = (ShipData.Thrust / ShipData.Weight) * accelerationFactor * (float)delta;
			_velocity += -GlobalTransform.Basis.Z * acceleration;
			_velocity = _velocity.LimitLength(maxSpeed);

		}
		else
		{
			// If we are close to the target, decelerate to a stop.
			_velocity = _velocity.MoveToward(Vector3.Zero, (ShipData.Thrust / ShipData.Weight) * (float)delta);
		}

		// Apply velocity to position
		GlobalPosition += _velocity * (float)delta;
	}
}
