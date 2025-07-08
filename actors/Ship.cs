using Godot;
using System;

public partial class Ship : Node3D
{
	// The target location the ship wants to face and move toward
	public Vector3 MoveTarget;
	[Export]
	required public ShipData ShipData;

	private Curve? _speedCurve;
	private Curve? _torqueCurve;
	private Curve? _accelerationCurve;
	private float _torque;
	private float _maxSpeed;
	private float _throttle;
	private float _targetThrottle;
	private float _throttleChangeTime;
	private float _throttleChangeStartValue;
	private const float ThrottleChangeDuration = 0.5f;

	// Rotation tracking for speed penalty
	private const int RotationTrackingFrames = 60 * 2;
	private float[] _rotationHistory = new float[RotationTrackingFrames];
	private int _rotationHistoryIndex;
	private float _accumulatedRotation;

	public void SetThrottle(float throttle)
	{
		var newTargetThrottle = Mathf.Clamp(throttle, 0.0f, 1.0f);

		if (Mathf.Abs(newTargetThrottle - _targetThrottle) > 0.001f)
		{
			_targetThrottle = newTargetThrottle;
			_throttleChangeStartValue = _throttle;
			_throttleChangeTime = 0.0f;
		}
	}

	public override void _Ready()
	{
		_speedCurve = GD.Load<Curve>("res://data/curves/speed.tres");
		_torqueCurve = GD.Load<Curve>("res://data/curves/torque.tres");
		_accelerationCurve = GD.Load<Curve>("res://data/curves/acceleration.tres");

		MoveTarget = GlobalPosition;
		_throttle = 0.0f;
		_targetThrottle = 0.0f;
		_throttleChangeTime = 0.0f;

		// Initialize rotation tracking
		_rotationHistoryIndex = 0;
		_accumulatedRotation = 0.0f;
		for (int i = 0; i < RotationTrackingFrames; i++)
		{
			_rotationHistory[i] = 0.0f;
		}

		RecalculateFromData();
	}

	public override void _PhysicsProcess(double delta)
	{
		UpdateThrottle(delta);
		LookAndMove(delta);
	}

	private void LookAndMove(double delta)
	{
		var directionToTarget = (MoveTarget - GlobalPosition).Normalized();

		var currentForward = -Basis.Z;
		var angleToTarget = currentForward.AngleTo(directionToTarget);
		var maxRotation = _torque * (float)delta;

		float rotationAmount;
		if (angleToTarget < maxRotation)
		{
			rotationAmount = angleToTarget;
			Basis = Transform.LookingAt(MoveTarget, Vector3.Up).Basis;
		}
		else
		{
			rotationAmount = maxRotation;
			var rotationAxis = currentForward.Cross(directionToTarget).Normalized();
			Basis = Basis.Rotated(rotationAxis, maxRotation);
		}

		// Update rotation history with rolling window
		_accumulatedRotation -= _rotationHistory[_rotationHistoryIndex]; // Remove old value
		_rotationHistory[_rotationHistoryIndex] = rotationAmount; // Add new value
		_accumulatedRotation += rotationAmount; // Add new value to total
		_rotationHistoryIndex = (_rotationHistoryIndex + 1) % RotationTrackingFrames;

		// Calculate speed reduction based on accumulated rotation over the tracking period
		// Maximum possible rotation over the tracking period
		var maxPossibleRotation = _torque * (float)delta * RotationTrackingFrames;
		var normalizedRotation = Mathf.Clamp(_accumulatedRotation / maxPossibleRotation, 0.0f, 1.0f);
		var speedMultiplier = 1.0f - _accelerationCurve?.Sample(normalizedRotation) ?? (1.0f - (normalizedRotation * 0.7f));

		// Move directly in the forward direction based on throttle and rotation penalty
		var forwardMovement = -GlobalTransform.Basis.Z * _throttle * _maxSpeed * speedMultiplier * (float)delta;
		GlobalPosition += forwardMovement;
	}

	private void RecalculateFromData()
	{
		_maxSpeed = _speedCurve?.Sample(ShipData.Thrust) ?? 1.0f;
		_torque = _torqueCurve?.Sample(ShipData.Thrust) ?? 1.0f;
	}

	private void UpdateThrottle(double delta)
	{
		if (Mathf.Abs(_throttle - _targetThrottle) > 0.001f)
		{
			_throttleChangeTime += (float)delta;
			var t = Mathf.Clamp(_throttleChangeTime / ThrottleChangeDuration, 0.0f, 1.0f);

			// Use smoothstep for smoother interpolation
			var smoothT = t * t * (3.0f - 2.0f * t);
			_throttle = Mathf.Lerp(_throttleChangeStartValue, _targetThrottle, smoothT);

			// Snap to target when very close to avoid floating point precision issues
			if (t >= 1.0f)
			{
				_throttle = _targetThrottle;
			}
		}
	}
}
