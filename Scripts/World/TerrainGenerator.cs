using System;
using Godot;
using TokisanGames;

namespace Trailblazer.World;

/// <summary>
/// Editor tool that generates a base landscape into a Terrain3D node:
/// rolling taiga hills, a winding river valley, and a flat base-camp site in the middle.
///
/// Usage: select this node in the editor, tweak the settings in the Inspector,
/// click "Generate Terrain", then save the scene (Ctrl+S) to store the terrain data.
/// After that, hand-sculpt details with Terrain3D's own brushes.
///
/// WARNING: generating replaces the whole terrain, including any hand sculpting.
/// </summary>
[Tool]
[GlobalClass]
public partial class TerrainGenerator : Node
{
	// Declared before any [ExportGroup] so the button sits at the top of the Inspector.
	[ExportToolButton("Generate Terrain")]
	public Callable GenerateButton => Callable.From(Generate);

	[Export] public NodePath TerrainPath = "../Terrain3D";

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

	public void Generate()
	{
		var node = GetNodeOrNull(TerrainPath);
		if (node == null || node.GetClass() != "Terrain3D")
		{
			GD.PushError($"TerrainGenerator: no Terrain3D node at '{TerrainPath}'.");
			return;
		}

		var terrain = Terrain3D.Bind(node);
		var data = terrain.Data;

		// Remove existing regions so we start clean.
		foreach (Variant location in data.RegionLocations.Duplicate())
			data.RemoveRegionl(location.AsVector2I(), false);

		float[] heights = BuildHeights();
		var bytes = new byte[heights.Length * sizeof(float)];
		Buffer.BlockCopy(heights, 0, bytes, 0, bytes.Length);
		var heightImage = Image.CreateFromData(SizeMeters, SizeMeters, false, Image.Format.Rf, bytes);

		// Images are [height, control, color]; we only provide height.
		var images = new Godot.Collections.Array { heightImage, new Variant(), new Variant() };
		var corner = new Vector3(-SizeMeters / 2f, 0, -SizeMeters / 2f);
		data.ImportImages(images, corner, 0, 1);

		GD.Print($"TerrainGenerator: generated {SizeMeters}x{SizeMeters} m terrain. Save the scene to keep it.");
	}

	private float[] BuildHeights()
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

		float HillHeight(float x, float z)
		{
			float wx = x + warp.GetNoise2D(x, z) * WarpStrength;
			float wz = z + warp.GetNoise2D(x + 5000, z - 5000) * WarpStrength;
			float n = hills.GetNoise2D(wx, wz) * 0.5f + 0.5f;  // 0..1
			return n * n * MaxHillHeight;                       // squared: wide lowlands, fewer steep peaks
		}

		float campHeight = HillHeight(0, 0);

		for (int pz = 0; pz < size; pz++)
		{
			float z = pz - half;
			for (int px = 0; px < size; px++)
			{
				float x = px - half;
				float h = HillHeight(x, z);

				if (CarveRiver)
				{
					float riverZ = RiverOffsetZ
						+ Mathf.Sin(x / 380f) * RiverMeander
						+ riverWobble.GetNoise1D(x) * RiverMeander * 0.5f;
					float distance = Mathf.Abs(z - riverZ);
					float t = Mathf.SmoothStep(0f, RiverValleyWidth, distance);
					h = Mathf.Lerp(RiverBedHeight, h, t);
				}

				float campDistance = Mathf.Sqrt(x * x + z * z);
				float c = Mathf.SmoothStep(BaseCampRadius, BaseCampRadius + BaseCampBlend, campDistance);
				h = Mathf.Lerp(campHeight, h, c);

				heights[pz * size + px] = h;
			}
		}

		return heights;
	}
}
