// Dll : Assembly-CSharp.dll
// Namespace: 
public class SceneEditObjectMeshCombiner : MonoBehaviour // TypeDefIndex: 349
{

	// Fields
	private static readonly string[] ShadersName; // 0x0
	private static readonly string[] CombinedShadersName; // 0x8
	private Dictionary<int, SceneEditObjectMeshCombiner.MeshesData>[] m_rendererDicArray; // 0x20
	private int _FrameTexID; // 0x28
	private int _BrightnessID; // 0x2C
	private int _LightingOnLowID; // 0x30
	private int _ColorID; // 0x34
	private int _FrameColorID; // 0x38
	private int _FrameWidthID; // 0x3C
	private GameObject m_combinedRoot; // 0x40
	private static readonly int MaxMeshTriangleCount; // 0x10
	private static readonly int MinMeshCombineCount; // 0x14
	private static readonly int MaxMeshVertexCount; // 0x18
	private bool haveCombinedMesh; // 0x48

	// Properties
	private int FrameTexID { get; }
	private int BrightnessID { get; }
	private int LightingOnLowID { get; }
	private int ColorID { get; }
	private int FrameColorID { get; }
	private int FrameWidthID { get; }

	// Methods

	// RVA: 0x2AA9CBC Offset: 0x2AA9CBC VA: 0x2AA9CBC
	private int get_FrameTexID() { }

	// RVA: 0x2AA9D2C Offset: 0x2AA9D2C VA: 0x2AA9D2C
	private int get_BrightnessID() { }

	// RVA: 0x2AA9D9C Offset: 0x2AA9D9C VA: 0x2AA9D9C
	private int get_LightingOnLowID() { }

	// RVA: 0x2AA9E0C Offset: 0x2AA9E0C VA: 0x2AA9E0C
	private int get_ColorID() { }

	// RVA: 0x2AA9E7C Offset: 0x2AA9E7C VA: 0x2AA9E7C
	private int get_FrameColorID() { }

	// RVA: 0x2AA9EEC Offset: 0x2AA9EEC VA: 0x2AA9EEC
	private int get_FrameWidthID() { }

	// RVA: 0x2AA9F5C Offset: 0x2AA9F5C VA: 0x2AA9F5C
	private void OnEnable() { }

	// RVA: 0x2AAB528 Offset: 0x2AAB528 VA: 0x2AAB528
	private void OnDisable() { }

	// RVA: 0x2AAA09C Offset: 0x2AAA09C VA: 0x2AAA09C
	private void ClassifyMeshRenderers() { }

	// RVA: 0x2AAB9F8 Offset: 0x2AAB9F8 VA: 0x2AAB9F8
	private void SplitMeshData() { }

	// RVA: 0x2AAA6DC Offset: 0x2AAA6DC VA: 0x2AAA6DC
	private void CombineMesh() { }

	// RVA: 0x2AAC610 Offset: 0x2AAC610 VA: 0x2AAC610
	private void BindPreZ(Renderer renderer) { }

	// RVA: 0x2AAB72C Offset: 0x2AAB72C VA: 0x2AAB72C
	private int CheckShader(MeshRenderer renderer) { }

	// RVA: 0x2AAB8EC Offset: 0x2AAB8EC VA: 0x2AAB8EC
	private bool CheckMesh(Mesh mesh) { }

	// RVA: 0x2AAC588 Offset: 0x2AAC588 VA: 0x2AAC588
	private bool CheckMeshesData(SceneEditObjectMeshCombiner.MeshesData data) { }

	// RVA: 0x2AAB5FC Offset: 0x2AAB5FC VA: 0x2AAB5FC
	private bool CheckStatic(MeshRenderer renderer) { }

	// RVA: 0x2AAC614 Offset: 0x2AAC614 VA: 0x2AAC614
	public void .ctor() { }

	// RVA: 0x2AAC6D4 Offset: 0x2AAC6D4 VA: 0x2AAC6D4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ShaderType // TypeDefIndex: 346
{

	// Fields
	public int value__; // 0x0
	public const SceneEditObjectMeshCombiner.ShaderType DiffuseColorTilling = 0;
	public const SceneEditObjectMeshCombiner.ShaderType UGCPainter = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MeshesData // TypeDefIndex: 347
{

	// Fields
	public List<MeshRenderer> renderers; // 0x10
	public List<MeshFilter> meshFilters; // 0x18
	public int vertexCount; // 0x20

	// Methods

	// RVA: 0x2AAB9F0 Offset: 0x2AAB9F0 VA: 0x2AAB9F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct CombineTextureKey // TypeDefIndex: 348
{

	// Fields
	public int texture_index0; // 0x0
	public int texture_index1; // 0x4
	public int texture_index2; // 0x8
	public int texture_index3; // 0xC
}
