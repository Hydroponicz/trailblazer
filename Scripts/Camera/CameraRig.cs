using Godot;
using Trailblazer.World;

namespace Trailblazer.Camera;

/// <summary>
/// Top-down "builder" camera.
///   WASD / arrow keys  - pan
///   Q / E              - rotate
///   Mouse wheel        - zoom
///   Middle mouse drag  - orbit (rotate + tilt)
///
/// Scene layout expected:
///   CameraRig (this, yaw + position)
///     Pitch   (Node3D, tilt)
///       Camera (Camera3D, pushed back along +Z by the zoom distance)
/// </summary>
public partial class CameraRig : Node3D
{
	[ExportGroup("Movement")]
	[Export] public float PanSpeed = 30f;           // metres/second at default zoom
	[Export] public float RotateSpeed = 90f;        // degrees/second for Q/E
	[Export] public float MouseOrbitSensitivity = 0.25f;
	[Export] public float Smoothing = 10f;          // higher = snappier
	[Export] public float MapLimit = 1000f;         // how far from the centre the camera may pan (metres)
	[Export] public float MinCameraClearance = 3f;  // keep the camera at least this far above the ground

	[ExportGroup("Zoom")]
	[Export] public float StartZoom = 40f;
	[Export] public float MinZoom = 8f;
	[Export] public float MaxZoom = 150f;
	[Export] public float ZoomStep = 0.12f;         // fraction per wheel tick

	[ExportGroup("Tilt")]
	[Export] public float StartPitch = -55f;
	[Export] public float MinPitch = -85f;          // looking almost straight down
	[Export] public float MaxPitch = -20f;          // shallow, cinematic angle

	private Node3D _pitchNode;
	private Camera3D _camera;

	// Current (smoothed) values
	private Vector3 _position;
	private float _yaw, _pitch, _zoom;

	// Target values that input changes
	private Vector3 _targetPosition;
	private float _targetYaw, _targetPitch, _targetZoom;

	private bool _orbiting;

	public override void _Ready()
	{
		_pitchNode = GetNode<Node3D>("Pitch");
		_camera = GetNode<Camera3D>("Pitch/Camera");

		_position = _targetPosition = Position;
		_yaw = _targetYaw = RotationDegrees.Y;
		_pitch = _targetPitch = StartPitch;
		_zoom = _targetZoom = StartZoom;

		ApplyTransform();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		switch (@event)
		{
			case InputEventMouseButton { ButtonIndex: MouseButton.WheelUp, Pressed: true }:
				_targetZoom = Mathf.Clamp(_targetZoom * (1f - ZoomStep), MinZoom, MaxZoom);
				break;

			case InputEventMouseButton { ButtonIndex: MouseButton.WheelDown, Pressed: true }:
				_targetZoom = Mathf.Clamp(_targetZoom * (1f + ZoomStep), MinZoom, MaxZoom);
				break;

			case InputEventMouseButton { ButtonIndex: MouseButton.Middle } mb:
				_orbiting = mb.Pressed;
				break;

			case InputEventMouseMotion motion when _orbiting:
				_targetYaw -= motion.Relative.X * MouseOrbitSensitivity;
				_targetPitch = Mathf.Clamp(_targetPitch - motion.Relative.Y * MouseOrbitSensitivity, MinPitch, MaxPitch);
				break;
		}
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;

		// --- Pan (relative to where the camera is facing) ---
		var move = Vector2.Zero;
		if (Input.IsPhysicalKeyPressed(Key.W) || Input.IsPhysicalKeyPressed(Key.Up)) move.Y -= 1;
		if (Input.IsPhysicalKeyPressed(Key.S) || Input.IsPhysicalKeyPressed(Key.Down)) move.Y += 1;
		if (Input.IsPhysicalKeyPressed(Key.A) || Input.IsPhysicalKeyPressed(Key.Left)) move.X -= 1;
		if (Input.IsPhysicalKeyPressed(Key.D) || Input.IsPhysicalKeyPressed(Key.Right)) move.X += 1;

		if (move != Vector2.Zero)
		{
			var yawBasis = new Basis(Vector3.Up, Mathf.DegToRad(_targetYaw));
			Vector3 direction = yawBasis * new Vector3(move.X, 0, move.Y).Normalized();
			float zoomFactor = _zoom / StartZoom; // pan faster when zoomed out
			_targetPosition += direction * PanSpeed * zoomFactor * dt;
		}

		// Stay inside the map and follow the ground height
		_targetPosition.X = Mathf.Clamp(_targetPosition.X, -MapLimit, MapLimit);
		_targetPosition.Z = Mathf.Clamp(_targetPosition.Z, -MapLimit, MapLimit);
		if (TerrainService.Instance != null)
			_targetPosition.Y = TerrainService.Instance.HeightAt(_targetPosition);

		// --- Rotate ---
		if (Input.IsPhysicalKeyPressed(Key.Q)) _targetYaw += RotateSpeed * dt;
		if (Input.IsPhysicalKeyPressed(Key.E)) _targetYaw -= RotateSpeed * dt;

		// --- Smooth toward targets (frame-rate independent) ---
		float t = 1f - Mathf.Exp(-Smoothing * dt);
		_position = _position.Lerp(_targetPosition, t);
		_yaw = Mathf.Lerp(_yaw, _targetYaw, t);
		_pitch = Mathf.Lerp(_pitch, _targetPitch, t);
		_zoom = Mathf.Lerp(_zoom, _targetZoom, t);

		ApplyTransform();
	}

	private void ApplyTransform()
	{
		Position = _position;
		RotationDegrees = new Vector3(0, _yaw, 0);
		_pitchNode.RotationDegrees = new Vector3(_pitch, 0, 0);
		_camera.Position = new Vector3(0, 0, _zoom);

		// Don't let the camera dip below a hill between it and the pivot.
		if (TerrainService.Instance != null)
		{
			Vector3 cameraPosition = _camera.GlobalPosition;
			float minY = TerrainService.Instance.HeightAt(cameraPosition) + MinCameraClearance;
			if (cameraPosition.Y < minY)
				Position += Vector3.Up * (minY - cameraPosition.Y);
		}
	}
}
