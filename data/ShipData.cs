using Godot;
using System;

[GlobalClass]
public partial class ShipData : Resource
{
  // Affects how quickly the ship rotates
  [Export]
  public float AngularThrust = 0.0f;

  // Affects how quickly the ship accelerates AND top speed
  [Export]
  public float Thrust = 0.0f;

  // Affects ship rotation and acceleration
  [Export]
  public float Weight = 0.0f;
}
