namespace Trailblazer.World;

/// <summary>
/// Texture slots in the Terrain3D texture list. Use these names instead of raw numbers,
/// e.g. the road tool paints <see cref="Gravel"/> under a gravel road.
/// Order must match <see cref="All"/>.
/// </summary>
public static class TerrainTextures
{
	public const int Grass = 0;
	public const int ForestFloor = 1;
	public const int Rock = 2;
	public const int Mud = 3;
	public const int DirtTrack = 4;
	public const int Gravel = 5;

	public readonly record struct Definition(int Id, string Name, string File, float UvScale);

	private const string Folder = "res://Terrain/Textures/";

	/// <summary>UvScale: higher = texture repeats more often (smaller detail).</summary>
	public static readonly Definition[] All =
	{
		new(Grass,       "Grass",        Folder + "sparse_grass",      0.30f),
		new(ForestFloor, "Forest floor", Folder + "forrest_ground_03", 0.30f),
		new(Rock,        "Rock",         Folder + "lichen_rock",       0.12f),
		new(Mud,         "Mud",          Folder + "brown_mud_02",      0.25f),
		new(DirtTrack,   "Dirt track",   Folder + "aerial_mud_1",      0.15f),
		new(Gravel,      "Gravel",       Folder + "gravel_road",       0.25f),
	};
}
