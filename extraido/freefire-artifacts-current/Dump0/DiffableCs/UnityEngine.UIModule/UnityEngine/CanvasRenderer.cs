// Dll : UnityEngine.UIModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/UI/CanvasRenderer.h")]
[NativeClass("UI::CanvasRenderer")]
public sealed class CanvasRenderer : Component // TypeDefIndex: 44500
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <isMask>k__BackingField; // 0x18

	// Properties
	public bool hasPopInstruction { get; set; }
	public int materialCount { get; set; }
	public int popMaterialCount { get; set; }
	public int absoluteDepth { get; }
	public bool hasMoved { get; }
	public bool cullTransparentMesh { get; set; }
	[NativeProperty("RectClipping", false)]
	public bool hasRectClipping { get; }
	[NativeProperty("Depth", false)]
	public int relativeDepth { get; }
	[NativeProperty("ShouldCull", false)]
	public bool cull { get; set; }
	[Obsolete("isMask is no longer supported.See EnableClipping for vertex clipping configuration", false)]
	public bool isMask { get; set; }
	public Vector2 clippingSoftness { get; set; }

	// Methods

	// RVA: 0x8E34448 Offset: 0x8E34448 VA: 0x8E34448
	public bool get_hasPopInstruction() { }

	// RVA: 0x8E34498 Offset: 0x8E34498 VA: 0x8E34498
	public void set_hasPopInstruction(bool value) { }

	// RVA: 0x8E344FC Offset: 0x8E344FC VA: 0x8E344FC
	public int get_materialCount() { }

	// RVA: 0x8E3454C Offset: 0x8E3454C VA: 0x8E3454C
	public void set_materialCount(int value) { }

	// RVA: 0x8E345B0 Offset: 0x8E345B0 VA: 0x8E345B0
	public int get_popMaterialCount() { }

	// RVA: 0x8E34600 Offset: 0x8E34600 VA: 0x8E34600
	public void set_popMaterialCount(int value) { }

	// RVA: 0x8E34664 Offset: 0x8E34664 VA: 0x8E34664
	public int get_absoluteDepth() { }

	// RVA: 0x8E346B4 Offset: 0x8E346B4 VA: 0x8E346B4
	public bool get_hasMoved() { }

	// RVA: 0x8E34704 Offset: 0x8E34704 VA: 0x8E34704
	public bool get_cullTransparentMesh() { }

	// RVA: 0x8E34754 Offset: 0x8E34754 VA: 0x8E34754
	public void set_cullTransparentMesh(bool value) { }

	// RVA: 0x8E347B8 Offset: 0x8E347B8 VA: 0x8E347B8
	public bool get_hasRectClipping() { }

	// RVA: 0x8E34808 Offset: 0x8E34808 VA: 0x8E34808
	public int get_relativeDepth() { }

	// RVA: 0x8E34858 Offset: 0x8E34858 VA: 0x8E34858
	public bool get_cull() { }

	// RVA: 0x8E348A8 Offset: 0x8E348A8 VA: 0x8E348A8
	public void set_cull(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8E3490C Offset: 0x8E3490C VA: 0x8E3490C
	public bool get_isMask() { }

	[CompilerGenerated]
	// RVA: 0x8E34914 Offset: 0x8E34914 VA: 0x8E34914
	public void set_isMask(bool value) { }

	// RVA: 0x8E3491C Offset: 0x8E3491C VA: 0x8E3491C
	public void SetColor(Color color) { }

	// RVA: 0x8E349F4 Offset: 0x8E349F4 VA: 0x8E349F4
	public Color GetColor() { }

	// RVA: 0x8E34AB8 Offset: 0x8E34AB8 VA: 0x8E34AB8
	public void EnableRectClipping(Rect rect) { }

	// RVA: 0x8E34B90 Offset: 0x8E34B90 VA: 0x8E34B90
	public Vector2 get_clippingSoftness() { }

	// RVA: 0x8E34C50 Offset: 0x8E34C50 VA: 0x8E34C50
	public void set_clippingSoftness(Vector2 value) { }

	// RVA: 0x8E34D24 Offset: 0x8E34D24 VA: 0x8E34D24
	public void DisableRectClipping() { }

	// RVA: 0x8E34D74 Offset: 0x8E34D74 VA: 0x8E34D74
	public void SetMaterial(Material material, int index) { }

	// RVA: 0x8E34DE0 Offset: 0x8E34DE0 VA: 0x8E34DE0
	public Material GetMaterial(int index) { }

	// RVA: 0x8E34E44 Offset: 0x8E34E44 VA: 0x8E34E44
	public void SetPopMaterial(Material material, int index) { }

	// RVA: 0x8E34EB0 Offset: 0x8E34EB0 VA: 0x8E34EB0
	public Material GetPopMaterial(int index) { }

	// RVA: 0x8E34F14 Offset: 0x8E34F14 VA: 0x8E34F14
	public void SetTexture(Texture texture) { }

	// RVA: 0x8E34F78 Offset: 0x8E34F78 VA: 0x8E34F78
	public void SetAlphaTexture(Texture texture) { }

	// RVA: 0x8E34FDC Offset: 0x8E34FDC VA: 0x8E34FDC
	public void SetMesh(Mesh mesh) { }

	// RVA: 0x8E35040 Offset: 0x8E35040 VA: 0x8E35040
	public Mesh GetMesh() { }

	// RVA: 0x8E35090 Offset: 0x8E35090 VA: 0x8E35090
	public void Clear() { }

	// RVA: 0x8E350E0 Offset: 0x8E350E0 VA: 0x8E350E0
	public float GetAlpha() { }

	// RVA: 0x8E3513C Offset: 0x8E3513C VA: 0x8E3513C
	public void SetAlpha(float alpha) { }

	// RVA: 0x8E351D8 Offset: 0x8E351D8 VA: 0x8E351D8
	public float GetInheritedAlpha() { }

	// RVA: 0x8E35228 Offset: 0x8E35228 VA: 0x8E35228
	public void SetMaterial(Material material, Texture texture) { }

	// RVA: 0x8E353A4 Offset: 0x8E353A4 VA: 0x8E353A4
	public Material GetMaterial() { }

	// RVA: 0x8E353FC Offset: 0x8E353FC VA: 0x8E353FC
	public static void SplitUIVertexStreams(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector3> normals, List<Vector4> tangents, List<int> indices) { }

	// RVA: 0x8E35530 Offset: 0x8E35530 VA: 0x8E35530
	public static void SplitUIVertexStreams(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<int> indices) { }

	// RVA: 0x8E35730 Offset: 0x8E35730 VA: 0x8E35730
	public static void CreateUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector3> normals, List<Vector4> tangents, List<int> indices) { }

	// RVA: 0x8E3583C Offset: 0x8E3583C VA: 0x8E3583C
	public static void CreateUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<int> indices) { }

	// RVA: 0x8E35994 Offset: 0x8E35994 VA: 0x8E35994
	public static void AddUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector3> normals, List<Vector4> tangents) { }

	// RVA: 0x8E35A9C Offset: 0x8E35A9C VA: 0x8E35A9C
	public static void AddUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents) { }

	[Obsolete("UI System now uses meshes.Generate a mesh and use 'SetMesh' instead", false)]
	// RVA: 0x8E35B40 Offset: 0x8E35B40 VA: 0x8E35B40
	public void SetVertices(List<UIVertex> vertices) { }

	[Obsolete("UI System now uses meshes.Generate a mesh and use 'SetMesh' instead", false)]
	// RVA: 0x8E35BBC Offset: 0x8E35BBC VA: 0x8E35BBC
	public void SetVertices(UIVertex[] vertices, int size) { }

	[StaticAccessor("UI")]
	// RVA: 0x8E356CC Offset: 0x8E356CC VA: 0x8E356CC
	private static void SplitIndicesStreamsInternal(object verts, object indices) { }

	[StaticAccessor("UI")]
	// RVA: 0x8E35628 Offset: 0x8E35628 VA: 0x8E35628
	private static void SplitUIVertexStreamsInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents) { }

	[StaticAccessor("UI")]
	// RVA: 0x8E358E8 Offset: 0x8E358E8 VA: 0x8E358E8
	private static void CreateUIVertexStreamInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents, object indices) { }

	// RVA: 0x8E36708 Offset: 0x8E36708 VA: 0x8E36708
	public void .ctor() { }

	// RVA: 0x8E34990 Offset: 0x8E34990 VA: 0x8E34990
	private void SetColor_Injected(ref Color color) { }

	// RVA: 0x8E34A54 Offset: 0x8E34A54 VA: 0x8E34A54
	private void GetColor_Injected(out Color ret) { }

	// RVA: 0x8E34B2C Offset: 0x8E34B2C VA: 0x8E34B2C
	private void EnableRectClipping_Injected(ref Rect rect) { }

	// RVA: 0x8E34BEC Offset: 0x8E34BEC VA: 0x8E34BEC
	private void get_clippingSoftness_Injected(out Vector2 ret) { }

	// RVA: 0x8E34CC0 Offset: 0x8E34CC0 VA: 0x8E34CC0
	private void set_clippingSoftness_Injected(ref Vector2 value) { }
}
