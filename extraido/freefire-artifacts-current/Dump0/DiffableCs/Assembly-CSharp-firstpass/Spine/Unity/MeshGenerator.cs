// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[Serializable]
public class MeshGenerator // TypeDefIndex: 41997
{

	// Fields
	public MeshGenerator.Settings settings; // 0x10
	private const float BoundsMinDefault = inf;
	private const float BoundsMaxDefault = -inf;
	private readonly ExposedList<Vector3> vertexBuffer; // 0x20
	private readonly ExposedList<Vector2> uvBuffer; // 0x28
	private readonly ExposedList<Color32> colorBuffer; // 0x30
	private readonly ExposedList<ExposedList<int>> submeshes; // 0x38
	private Vector2 meshBoundsMin; // 0x40
	private Vector2 meshBoundsMax; // 0x48
	private float meshBoundsThickness; // 0x50
	private int submeshIndex; // 0x54
	private SkeletonClipping clipper; // 0x58
	private float[] tempVerts; // 0x60
	private int[] regionTriangles; // 0x68
	private Vector3[] normals; // 0x70
	private Vector4[] tangents; // 0x78
	private Vector2[] tempTanBuffer; // 0x80
	private ExposedList<Vector2> uv2; // 0x88
	private ExposedList<Vector2> uv3; // 0x90
	private static List<Vector3> AttachmentVerts; // 0x0
	private static List<Vector2> AttachmentUVs; // 0x8
	private static List<Color32> AttachmentColors32; // 0x10
	private static List<int> AttachmentIndices; // 0x18

	// Properties
	public int VertexCount { get; }
	public MeshGeneratorBuffers Buffers { get; }

	// Methods

	// RVA: 0x1453CDC Offset: 0x1453CDC VA: 0x1453CDC
	public int get_VertexCount() { }

	// RVA: 0x1453CF8 Offset: 0x1453CF8 VA: 0x1453CF8
	public MeshGeneratorBuffers get_Buffers() { }

	// RVA: 0x1453DB0 Offset: 0x1453DB0 VA: 0x1453DB0
	public void .ctor() { }

	// RVA: 0x14540AC Offset: 0x14540AC VA: 0x14540AC
	public static void GenerateSingleSubmeshInstruction(SkeletonRendererInstruction instructionOutput, Skeleton skeleton, Material material) { }

	// RVA: 0x14546A8 Offset: 0x14546A8 VA: 0x14546A8
	public static void GenerateSkeletonRendererInstruction(SkeletonRendererInstruction instructionOutput, Skeleton skeleton, Dictionary<Slot, Material> customSlotMaterials, List<Slot> separatorSlots, bool generateMeshOverride, bool immutableTriangles = false) { }

	// RVA: 0x1454F10 Offset: 0x1454F10 VA: 0x1454F10
	public static void TryReplaceMaterials(ExposedList<SubmeshInstruction> workingSubmeshInstructions, Dictionary<Material, Material> customMaterialOverride) { }

	// RVA: 0x1455004 Offset: 0x1455004 VA: 0x1455004
	public void Begin() { }

	// RVA: 0x14550E0 Offset: 0x14550E0 VA: 0x14550E0
	public void AddSubmesh(SubmeshInstruction instruction, bool updateTriangles = true) { }

	// RVA: 0x14560E0 Offset: 0x14560E0 VA: 0x14560E0
	public void BuildMesh(SkeletonRendererInstruction instruction, bool updateTriangles) { }

	// RVA: 0x1456184 Offset: 0x1456184 VA: 0x1456184
	public void BuildMeshWithArrays(SkeletonRendererInstruction instruction, bool updateTriangles) { }

	// RVA: 0x1455EEC Offset: 0x1455EEC VA: 0x1455EEC
	private void AddAttachmentTintBlack(float r2, float g2, float b2, float a, int vertexCount) { }

	// RVA: 0x14574E4 Offset: 0x14574E4 VA: 0x14574E4
	public void FillVertexData(Mesh mesh) { }

	// RVA: 0x1457A38 Offset: 0x1457A38 VA: 0x1457A38
	public void FillLateVertexData(Mesh mesh) { }

	// RVA: 0x1457FB0 Offset: 0x1457FB0 VA: 0x1457FB0
	public void FillTriangles(Mesh mesh) { }

	// RVA: 0x1457BF8 Offset: 0x1457BF8 VA: 0x1457BF8
	internal static void SolveTangents2DEnsureSize(ref Vector4[] tangentBuffer, ref Vector2[] tempTanBuffer, int vertexCount, int vertexBufferLength) { }

	// RVA: 0x1457CE0 Offset: 0x1457CE0 VA: 0x1457CE0
	internal static void SolveTangents2DTriangles(Vector2[] tempTanBuffer, int[] triangles, int triangleCount, Vector3[] vertices, Vector2[] uvs, int vertexCount) { }

	// RVA: 0x1457EC8 Offset: 0x1457EC8 VA: 0x1457EC8
	internal static void SolveTangents2DBuffer(Vector4[] tangents, Vector2[] tempTanBuffer, int vertexCount) { }

	// RVA: 0x1458060 Offset: 0x1458060 VA: 0x1458060
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public struct Settings // TypeDefIndex: 41996
{

	// Fields
	public bool useClipping; // 0x0
	[Range(-0.1, 0)]
	[Space]
	public float zSpacing; // 0x4
	[Header("Vertex Data")]
	[Space]
	public bool pmaVertexColors; // 0x8
	public bool tintBlack; // 0x9
	[Tooltip("Enable when using Additive blend mode at SkeletonGraphic under a CanvasGroup. When enabled, Additive alpha value is stored at uv2.g instead of color.a to capture CanvasGroup modifying color.a.")]
	public bool canvasGroupTintBlack; // 0xA
	public bool calculateTangents; // 0xB
	public bool addNormals; // 0xC
	public bool immutableTriangles; // 0xD

	// Properties
	public static MeshGenerator.Settings Default { get; }

	// Methods

	// RVA: 0x14540A0 Offset: 0x14540A0 VA: 0x14540A0
	public static MeshGenerator.Settings get_Default() { }
}
