using Godot;
using TokisanGames;

namespace Trailblazer.World;

/// <summary>
/// One place for gameplay code to ask questions about the ground:
/// height, surface normal and slope. Roads, vehicles and buildings use this.
///
/// Access it from anywhere with <c>TerrainService.Instance</c>.
/// </summary>
public partial class TerrainService : Node
{
	public static TerrainService Instance { get; private set; }

	[Export] public NodePath TerrainPath = "../Terrain3D";

	/// <summary>Height used where there is no terrain (outside the map or in a hole).</summary>
	[Export] public float FallbackHeight = 0f;

	public Terrain3D Terrain { get; private set; }

	public override void _EnterTree() => Instance = this;

	public override void _ExitTree()
	{
		if (Instance == this) Instance = null;
	}

	public override void _Ready()
	{
		var node = GetNodeOrNull(TerrainPath);
		if (node == null || node.GetClass() != "Terrain3D")
		{
			GD.PushError($"TerrainService: no Terrain3D node at '{TerrainPath}'.");
			return;
		}
		Terrain = Terrain3D.Bind(node);
	}

	/// <summary>True if there is terrain at this position (not outside the map and not a hole).</summary>
	public bool HasGround(Vector3 position)
	{
		if (Terrain == null) return false;
		return !double.IsNaN(Terrain.Data.GetHeight(position));
	}

	/// <summary>Ground height in metres at the X/Z of <paramref name="position"/>.</summary>
	public float HeightAt(Vector3 position)
	{
		if (Terrain == null) return FallbackHeight;
		double h = Terrain.Data.GetHeight(position);
		return double.IsNaN(h) ? FallbackHeight : (float)h;
	}

	/// <summary>The same position, moved onto the ground surface.</summary>
	public Vector3 SnapToGround(Vector3 position) => new(position.X, HeightAt(position), position.Z);

	/// <summary>Surface normal (points away from the ground). Straight up if there is no terrain.</summary>
	public Vector3 NormalAt(Vector3 position)
	{
		if (Terrain == null) return Vector3.Up;
		Vector3 n = Terrain.Data.GetNormal(position);
		return n.IsFinite() && n != Vector3.Zero ? n.Normalized() : Vector3.Up;
	}

	/// <summary>Slope in degrees: 0 = flat, 90 = vertical cliff.</summary>
	public float SlopeDegreesAt(Vector3 position)
		=> Mathf.RadToDeg(NormalAt(position).AngleTo(Vector3.Up));
}
