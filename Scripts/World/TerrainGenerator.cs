using System;
using Godot;
using TokisanGames;

namespace Trailblazer.World;

/// <summary>
/// Editor tool that builds the base landscape into a Terrain3D node:
/// rolling taiga hills, a winding river valley, a flat base-camp site in the middle,
/// and ground painting (grass, forest floor patches, rock on slopes, mud in the valley).
///
/// Usage (select this node in the editor):
///   1. "Apply Textures"   - sets up the terrain textures (only needed once, or after changing them)
///   2. "Generate Terrain" - builds the landscape and paints the ground
///   3. Save the scene (Ctrl+S) to store the result.
/// Afterwards, hand-sculpt and hand-paint details with Terrain3D's own tools.
///
/// WARNING: "Generate Terrain" replaces the whole terrain, including hand sculpting and painting.
/// </summary>
[Tool]
[GlobalClass]
public partial class TerrainGenerator : Node
{
	// Declared before any [ExportGroup] so the buttons sit at the top of the Inspector.
	[ExportToolButton("Apply Textures")]
	public Callable ApplyTexturesButton => Callable.From(ApplyTextures);

	[ExportToolButton("Generate Terrain")]
	public Callable GenerateButton => Callable.From(Generate);

	[Export] public NodePath TerrainPath = "../Terrain3D";
	[Export(PropertyHint.File, "*.tres")] public string AssetsPath = "res://Terrain/TerrainAssets.tres";

	[ExportGroup("Size")]
	[Export(PropertyHint.Range, "256,4096,256")] public int SizeMeters = 2048;
	[Export] public float MaxHillHeight = 70f;

	[ExportGroup("Hills")]
	[Export] public int Seed = 1957;
	[Export] public float HillFrequency = 0.0015f;
	[Export(PropertyHint.Range, "1,10")] public int Octaves = 6;
	[Export] public float WarpStrength = 120f;   // bends the hills so they don't look like noise

	[ExportGroup("River valley")]
	[Export] public bool CarveRiver = true;
	[Export] public float RiverOffsetZ = 320f;    // how far the river runs from the camp (metres)
	[Export] public float RiverMeander = 160f;   // how far the river swings side to side
	[Export] public float RiverBedHeight = -4f;
	[Export] public float RiverValleyWidth = 140f;

	[ExportGroup("Base camp")]
	[Export] public float BaseCampRadius = 70f;  // fully flat inside this radius
	[Export] public float BaseCampBlend = 120f;  // then blends back into the hills

	[ExportGroup("Ground painting")]
	[Export] public float RockStartSlope = 26f;  // degrees: rock starts showing
	[Export] public float RockFullSlope = 38f;   // degrees: fully rock
	[Export(PropertyHint.Range, "0,1")] public float MudValleyFraction = 0.35f; // share of the valley that is mud
	[Export(PropertyHint.Range, "-1,1")] public float ForestCoverage = 0.1f;    // higher = more forest floor

	// ---------------------------------------------------------------- textures

	public void ApplyTextures()
	{
		var terrain = FindTerrain();
		if (terrain == null) return;

		var assets = Terrain3DAssets.Instantiate();
		foreach (var def in TerrainTextures.All)
		{
			var albedo = GD.Load<Texture2D>(def.File + "_alb_ht.dds");
			var normal = GD.Load<Texture2D>(def.File + "_nrm_rgh.dds");
			if (albedo == null || normal == null)
			{
				GD.PushError($"TerrainGenerator: missing texture files for '{def.Name}' ({def.File}_*.dds).");
				return;
			}

			var texture = Terrain3DTextureAsset.Instantiate();
			texture.Name = def.Name;
			texture.AlbedoTexture = albedo;
			texture.NormalTexture = normal;
			texture.UvScale = def.UvScale;
			assets.SetTextureAsset(def.Id, texture);
		}

		// Save to its own file so the scene file stays small and readable.
		var error = ResourceSaver.Save(assets, AssetsPath, ResourceSaver.SaverFlags.ChangePath);
		if (error != Error.Ok)
		{
			GD.PushError($"TerrainGenerator: could not save '{AssetsPath}': {error}");
			return;
		}

		terrain.Assets = assets;
		GD.Print($"TerrainGenerator: applied {TerrainTextures.All.Length} textures. Save the scene to keep them.");
	}

	// ---------------------------------------------------------------- landscape

	public void Generate()
	{
		var terrain = FindTerrain();
		if (terrain == null) return;
		var data = terrain.Data;

		// Remove existing regions so we start clean.
		foreach (Variant location in data.RegionLocations.Duplicate())
			data.RemoveRegionl(location.AsVector2I(), false);

		var (heights, riverDistance) = BuildHeights();
		uint[] control = BuildControl(heights, riverDistance);

		var images = new Godot.Collections.Array
		{
			MakeImage(heights),
			MakeImage(control),  // control map: texture ids + blend, stored as raw 32-bit values
			new Variant(),       // no colour map
		};
		var corner = new Vector3(-SizeMeters / 2f, 0, -SizeMeters / 2f);
		data.ImportImages(images, corner, 0, 1);

		GD.Print($"TerrainGenerator: generated and painted {SizeMeters}x{SizeMeters} m terrain. Save the scene to keep it.");
	}

	private (float[] heights, float[] riverDistance) BuildHeights()
	{
		var hills = new FastNoiseLite
		{
			Seed = Seed,
			NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth,
			Frequency = HillFrequency,
			FractalType = FastNoiseLite.FractalTypeEnum.Fbm,
			FractalOctaves = Octaves,
			FractalGain = 0.45f,
		};
		var warp = new FastNoiseLite
		{
			Seed = Seed + 1,
			NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth,
			Frequency = HillFrequency * 0.5f,
		};
		var riverWobble = new FastNoiseLite
		{
			Seed = Seed + 2,
			NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth,
			Frequency = 0.004f,
		};

		int size = SizeMeters;
		float half = size / 2f;
		var heights = new float[size * size];
		var riverDistance = new float[size * size];

		float HillHeight(float x, float z)
		{
			float wx = x + warp.GetNoise2D(x, z) * WarpStrength;
			float wz = z + warp.GetNoise2D(x + 5000, z - 5000) * WarpStrength;
			float n = hills.GetNoise2D(wx, wz) * 0.5f + 0.5f;  // 0..1
			return n * n * MaxHillHeight;                       // squared: wide lowlands, fewer steep peaks
		}

		float campHeight = HillHeight(0, 0);

		for (int px = 0; px < size; px++)
		{
			float x = px - half;
			// The river's path only depends on x, so work it out once per column.
			float riverZ = RiverOffsetZ
				+ Mathf.Sin(x / 380f) * RiverMeander
				+ riverWobble.GetNoise1D(x) * RiverMeander * 0.5f;

			for (int pz = 0; pz < size; pz++)
			{
				float z = pz - half;
				int i = pz * size + px;
				float h = HillHeight(x, z);

				float distance = CarveRiver ? Mathf.Abs(z - riverZ) : float.MaxValue;
				riverDistance[i] = distance;
				if (CarveRiver)
				{
					float t = Mathf.SmoothStep(0f, RiverValleyWidth, distance);
					h = Mathf.Lerp(RiverBedHeight, h, t);
				}

				float campDistance = Mathf.Sqrt(x * x + z * z);
				float c = Mathf.SmoothStep(BaseCampRadius, BaseCampRadius + BaseCampBlend, campDistance);
				h = Mathf.Lerp(campHeight, h, c);

				heights[i] = h;
			}
		}

		return (heights, riverDistance);
	}

	// ---------------------------------------------------------------- ground painting

	private uint[] BuildControl(float[] heights, float[] riverDistance)
	{
		var patches = new FastNoiseLite
		{
			Seed = Seed + 3,
			NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth,
			Frequency = 0.012f,
			FractalType = FastNoiseLite.FractalTypeEnum.Fbm,
			FractalOctaves = 3,
		};

		int size = SizeMeters;
		float half = size / 2f;
		var control = new uint[size * size];
		float mudFull = RiverValleyWidth * MudValleyFraction;
		float mudEdge = RiverValleyWidth * Mathf.Min(MudValleyFraction + 0.25f, 1f);

		for (int pz = 0; pz < size; pz++)
		{
			for (int px = 0; px < size; px++)
			{
				int i = pz * size + px;
				float slope = SlopeDegrees(heights, size, px, pz);
				float rock = Mathf.SmoothStep(RockStartSlope, RockFullSlope, slope);

				// What the ground would be if it weren't steep: mud near the river, else grass/forest.
				float mud = 1f - Mathf.SmoothStep(mudFull, mudEdge, riverDistance[i]);
				float forest = Mathf.SmoothStep(-0.15f, 0.15f, patches.GetNoise2D(px - half, pz - half) + ForestCoverage);
				int ground = forest > 0.5f ? TerrainTextures.ForestFloor : TerrainTextures.Grass;

				if (rock > 0.01f)
					control[i] = EncodeControl(mud > 0.5f ? TerrainTextures.Mud : ground, TerrainTextures.Rock, rock);
				else if (mud > 0.01f)
					control[i] = EncodeControl(ground, TerrainTextures.Mud, mud);
				else
					control[i] = EncodeControl(TerrainTextures.Grass, TerrainTextures.ForestFloor, forest);
			}
		}

		return control;
	}

	private static float SlopeDegrees(float[] heights, int size, int px, int pz)
	{
		int x0 = Math.Max(px - 1, 0), x1 = Math.Min(px + 1, size - 1);
		int z0 = Math.Max(pz - 1, 0), z1 = Math.Min(pz + 1, size - 1);
		float dx = (heights[pz * size + x1] - heights[pz * size + x0]) / (x1 - x0);
		float dz = (heights[z1 * size + px] - heights[z0 * size + px]) / (z1 - z0);
		return Mathf.RadToDeg(Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz)));
	}

	/// <summary>
	/// Terrain3D control map value: base texture (bits 27-31), overlay texture (bits 22-26)
	/// and blend 0-255 (bits 14-21). Autoshader, holes and navigation bits are left off.
	/// </summary>
	public static uint EncodeControl(int baseId, int overlayId, float blend)
	{
		uint b = (uint)Mathf.Clamp(Mathf.RoundToInt(blend * 255f), 0, 255);
		return ((uint)baseId & 0x1Fu) << 27 | ((uint)overlayId & 0x1Fu) << 22 | b << 14;
	}

	// ---------------------------------------------------------------- helpers

	private Terrain3D FindTerrain()
	{
		var node = GetNodeOrNull(TerrainPath);
		if (node == null || node.GetClass() != "Terrain3D")
		{
			GD.PushError($"TerrainGenerator: no Terrain3D node at '{TerrainPath}'.");
			return null;
		}
		return Terrain3D.Bind(node);
	}

	private Image MakeImage<T>(T[] values) where T : struct
	{
		var bytes = new byte[Buffer.ByteLength(values)];
		Buffer.BlockCopy(values, 0, bytes, 0, bytes.Length);
		return Image.CreateFromData(SizeMeters, SizeMeters, false, Image.Format.Rf, bytes);
	}
}
