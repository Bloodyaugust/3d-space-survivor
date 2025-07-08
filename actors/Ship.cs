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
	private Curve? _torqueCurve;
	// Current rotational velocity of the ship
	private Vector3 _angularVelocity;
	// Current velocity of the ship
	private Vector3 _velocity;
	private float _torque;
	private float _maxAcceleration;
	private float _maxSpeed;
	private float _throttle;
	private bool _braking;

	public void SetBraking(bool braking)
	{
		_braking = braking;

		if (braking)
		{
			_throttle = 0.0f;
		}
	}

	public void SetThrottle(float throttle)
	{
		_throttle = Mathf.Clamp(throttle, 0.0f, 1.0f);
	}

	public override void _Ready()
	{
		_accelerationCurve = GD.Load<Curve>("res://data/curves/acceleration.tres");
		_speedCurve = GD.Load<Curve>("res://data/curves/speed.tres");
		_torqueCurve = GD.Load<Curve>("res://data/curves/torque.tres");

		MoveTarget = GlobalPosition;
		RecalculateFromData();
	}

	public override void _PhysicsProcess(double delta)
	{
		LookAndMove(delta);
	}

	private void LookAndMove(double delta)
	{
		var directionToTarget = (MoveTarget - GlobalPosition).Normalized();

		var currentForward = -Basis.Z;
		var angleToTarget = currentForward.AngleTo(directionToTarget);
		var maxRotation = _torque * (float)delta;
		if (angleToTarget < maxRotation)
		{
			Basis = Transform.LookingAt(MoveTarget, Vector3.Up).Basis;
		}
		else
		{
			var rotationAxis = currentForward.Cross(directionToTarget).Normalized();
			Basis = Basis.Rotated(rotationAxis, maxRotation);
		}

		if (!_braking)
		{
			var acceleration = _throttle * _maxAcceleration * (float)delta;
			_velocity += -GlobalTransform.Basis.Z * acceleration;
			_velocity = _velocity.LimitLength(_maxSpeed);
		}
		else
		{
			_velocity += -_velocity.Normalized() * _maxAcceleration * (float)delta;

			if (_velocity.LengthSquared() < 0.1f)
			{
				_velocity = Vector3.Zero;
			}
		}

		// Apply velocity to position
		GlobalPosition += _velocity * (float)delta;
	}

	private void RecalculateFromData()
	{
		_maxAcceleration = _accelerationCurve?.Sample(ShipData.Thrust) ?? 1.0f;
		_maxSpeed = _speedCurve?.Sample(ShipData.Thrust) ?? 1.0f;
		_torque = _torqueCurve?.Sample(ShipData.Thrust) ?? 1.0f;
	}
}
