// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Internal/Draw Call")]
[ExecuteInEditMode]
public class UIDrawCall : MonoBehaviour, IOnWillRenderObjectInterface // TypeDefIndex: 41648
{

	// Fields
	public static bool ClearListRefs; // 0x0
	private static BetterList<UIDrawCall> mActiveList; // 0x8
	private static BetterList<UIDrawCall> mInactiveList; // 0x10
	public static bool fixNGUINaNByClearRemainBuffer; // 0x18
	public static bool enableIndexBuffOpt; // 0x19
	public static bool enableUIDrawCallCacheSharedMaterial; // 0x1A
	public static bool enableClipParamCache; // 0x1B
	[CompilerGenerated]
	private static bool <UseNativeMeshWrite>k__BackingField; // 0x1C
	private static bool sNativeMeshWriteInitialized; // 0x1D
	private static int mUnifiedIndexBufferVertSize; // 0x20
	private static List<int> mUnifiedIndexBuffer; // 0x28
	public static bool enableTrimListInIOS; // 0x30
	private static Material[] s_SharedEmptyMatArray; // 0x38
	private static List<Vector4> s_TempUV2List; // 0x40
	private const string guiShaderName = "GUI/Text Shader";
	private const string unlitShaderName = "Unlit/Text";
	private const string unlitTransShaderName1 = "Unlit/Transparent Colored";
	private const string unlitTransShaderName2 = "Unlit/Transparent Colored(NoTexture)";
	private const string unlitTransAlphaShaderName = "Unlit/TransparentAlphaSeperate";
	private static Dictionary<string, string> highFreqShaderNameMap; // 0x48
	public static bool UseShaderNameCache; // 0x50
	private static Dictionary<int, string> mShaderNameCaches; // 0x58
	[HideInInspector]
	public int widgetCount; // 0x20
	[HideInInspector]
	public int depthStart; // 0x24
	[HideInInspector]
	public int depthEnd; // 0x28
	[HideInInspector]
	public UIPanel manager; // 0x30
	[HideInInspector]
	public UIPanel panel; // 0x38
	[HideInInspector]
	public Texture2D clipTexture; // 0x40
	[HideInInspector]
	public bool alwaysOnScreen; // 0x48
	[HideInInspector]
	public BetterList<Vector3> verts; // 0x50
	[HideInInspector]
	public BetterList<Vector3> norms; // 0x58
	[HideInInspector]
	public BetterList<Vector4> tans; // 0x60
	[HideInInspector]
	public BetterList<Vector2> uvs; // 0x68
	[HideInInspector]
	public BetterList<Vector4> uv2s; // 0x70
	[HideInInspector]
	public BetterList<Vector4> uv3s; // 0x78
	[HideInInspector]
	public BetterList<Color> cols; // 0x80
	[HideInInspector]
	public bool alwaysRefreshMaterial; // 0x88
	private Material mMaterial; // 0x90
	private Texture mTexture; // 0x98
	private Shader mShader; // 0xA0
	private int mClipCount; // 0xA8
	private Transform mTrans; // 0xB0
	private Mesh mMesh; // 0xB8
	private MeshFilter mFilter; // 0xC0
	private MeshRenderer mRenderer; // 0xC8
	private Material mDynamicMat; // 0xD0
	private int[] mIndices; // 0xD8
	private int mIdxCount; // 0xE0
	private bool mRebuildMat; // 0xE4
	private bool mLegacyShader; // 0xE5
	private int mRenderQueue; // 0xE8
	private int mTriangles; // 0xEC
	public static bool DestroyMeshForInactive; // 0x60
	public static int KeepMeshCnt; // 0x64
	public static int DestroyMeshMinVerts; // 0x68
	public static int CheckMeshMaxCnt; // 0x6C
	private static int DestroyMeshCnt; // 0x70
	private static int RecreateMeshCnt; // 0x74
	private static int CheckMeshLastPos; // 0x78
	private Material mCachedSharedMaterial; // 0xF0
	private Vector4[] mLastClipRange; // 0xF8
	private Vector4[] mLastClipArgs; // 0x100
	private int mClipParamValidMask; // 0x108
	private Texture mLastClipTexture; // 0x110
	private bool mLastClipTextureValid; // 0x118
	private bool mUpdateClipping; // 0x119
	public bool isDirty; // 0x11A
	private bool mTextureClip; // 0x11B
	public UIDrawCall.OnRenderCallback onRender; // 0x120
	private string mSortingLayerName; // 0x128
	public Shader baseShader; // 0x130
	private static readonly VertexAttributeDescriptor[][] s_NativeVertexAttributeLayouts; // 0x80
	private static bool mInitIndexBuffer; // 0x88
	private const int initIndexBufferCache = 8;
	private const int maxIndexBufferCache = 18;
	private static List<int[]> mCache; // 0x90
	private static int[] ClipRange; // 0x98
	private static int[] ClipArgs; // 0xA0
	private static int clipTexID; // 0xA8
	private static int clipSharpnessID; // 0xAC

	// Properties
	[Obsolete("Use UIDrawCall.activeList")]
	public static BetterList<UIDrawCall> list { get; }
	public static BetterList<UIDrawCall> activeList { get; }
	public static BetterList<UIDrawCall> inactiveList { get; }
	public static bool UseNativeMeshWrite { get; set; }
	public int renderQueue { get; set; }
	public int sortingOrder { get; set; }
	public string sortingLayerName { get; set; }
	public int finalRenderQueue { get; }
	public Transform cachedTransform { get; }
	public Material baseMaterial { get; set; }
	public Material dynamicMaterial { get; }
	public Renderer Renderer { get; }
	public Texture mainTexture { get; set; }
	public Shader shader { get; set; }
	public int triangles { get; }
	public bool isClipped { get; }

	// Methods

	// RVA: 0x14CC09C Offset: 0x14CC09C VA: 0x14CC09C
	public static BetterList<UIDrawCall> get_list() { }

	// RVA: 0x14CC118 Offset: 0x14CC118 VA: 0x14CC118
	public static BetterList<UIDrawCall> get_activeList() { }

	// RVA: 0x14CC194 Offset: 0x14CC194 VA: 0x14CC194
	public static BetterList<UIDrawCall> get_inactiveList() { }

	[CompilerGenerated]
	// RVA: 0x14CC210 Offset: 0x14CC210 VA: 0x14CC210
	public static bool get_UseNativeMeshWrite() { }

	[CompilerGenerated]
	// RVA: 0x14CC28C Offset: 0x14CC28C VA: 0x14CC28C
	private static void set_UseNativeMeshWrite(bool value) { }

	// RVA: 0x14CC318 Offset: 0x14CC318 VA: 0x14CC318
	public static void SetUseNativeMeshWrite(bool value) { }

	// RVA: 0x14CC430 Offset: 0x14CC430 VA: 0x14CC430
	public BetterList<Vector4> GetUV2s() { }

	// RVA: 0x14CC520 Offset: 0x14CC520 VA: 0x14CC520
	public BetterList<Vector4> GetUV3s() { }

	// RVA: 0x14CC610 Offset: 0x14CC610 VA: 0x14CC610
	public int get_renderQueue() { }

	// RVA: 0x14CC618 Offset: 0x14CC618 VA: 0x14CC618
	public void set_renderQueue(int value) { }

	// RVA: 0x14CC6D8 Offset: 0x14CC6D8 VA: 0x14CC6D8
	public int get_sortingOrder() { }

	// RVA: 0x14CC790 Offset: 0x14CC790 VA: 0x14CC790
	public void set_sortingOrder(int value) { }

	// RVA: 0x14CC86C Offset: 0x14CC86C VA: 0x14CC86C
	public string get_sortingLayerName() { }

	// RVA: 0x14CC918 Offset: 0x14CC918 VA: 0x14CC918
	public void set_sortingLayerName(string value) { }

	// RVA: 0x14CCA00 Offset: 0x14CCA00 VA: 0x14CCA00
	public int get_finalRenderQueue() { }

	// RVA: 0x14CCABC Offset: 0x14CCABC VA: 0x14CCABC
	public Transform get_cachedTransform() { }

	// RVA: 0x14CCB14 Offset: 0x14CCB14 VA: 0x14CCB14
	public Material get_baseMaterial() { }

	// RVA: 0x14CCB1C Offset: 0x14CCB1C VA: 0x14CCB1C
	public void set_baseMaterial(Material value) { }

	// RVA: 0x14CCBF4 Offset: 0x14CCBF4 VA: 0x14CCBF4
	public Material get_dynamicMaterial() { }

	// RVA: 0x14CCBFC Offset: 0x14CCBFC VA: 0x14CCBFC
	public Renderer get_Renderer() { }

	// RVA: 0x14CCC04 Offset: 0x14CCC04 VA: 0x14CCC04
	public Texture get_mainTexture() { }

	// RVA: 0x14CCC0C Offset: 0x14CCC0C VA: 0x14CCC0C
	public void set_mainTexture(Texture value) { }

	// RVA: 0x14CCCD0 Offset: 0x14CCCD0 VA: 0x14CCCD0
	public Shader get_shader() { }

	// RVA: 0x14CCCD8 Offset: 0x14CCCD8 VA: 0x14CCCD8
	public void set_shader(Shader value) { }

	// RVA: 0x14CCDB0 Offset: 0x14CCDB0 VA: 0x14CCDB0
	public int get_triangles() { }

	// RVA: 0x14CCE5C Offset: 0x14CCE5C VA: 0x14CCE5C
	public bool get_isClipped() { }

	// RVA: 0x14CCE6C Offset: 0x14CCE6C VA: 0x14CCE6C
	private void CreateMaterial() { }

	// RVA: 0x14CDC64 Offset: 0x14CDC64 VA: 0x14CDC64
	private void SetDCRenderMaterial(Material[] matArray) { }

	// RVA: 0x14CDCD0 Offset: 0x14CDCD0 VA: 0x14CDCD0
	private Material RebuildMaterial() { }

	// RVA: 0x14CE07C Offset: 0x14CE07C VA: 0x14CE07C
	private void UpdateMaterials() { }

	// RVA: 0x14CE258 Offset: 0x14CE258 VA: 0x14CE258
	private bool IsRendererMaterialOutOfSync() { }

	// RVA: 0x14CDC30 Offset: 0x14CDC30 VA: 0x14CDC30
	private void InvalidateClipParamCache() { }

	// RVA: 0x14CE3B0 Offset: 0x14CE3B0 VA: 0x14CE3B0
	private static bool SameVector4(ref Vector4 a, ref Vector4 b) { }

	// RVA: 0x14CE3FC Offset: 0x14CE3FC VA: 0x14CE3FC
	public void UpdateGeometry(int widgetCount) { }

	// RVA: 0x14CFC50 Offset: 0x14CFC50 VA: 0x14CFC50
	private static VertexAttributeDescriptor[][] CreateNativeVertexAttributeLayouts() { }

	// RVA: 0x14CFEEC Offset: 0x14CFEEC VA: 0x14CFEEC
	private static VertexAttributeDescriptor[] GetNativeVertexAttributeLayout(bool generateNormals, bool hasUV2, bool hasUV3) { }

	// RVA: 0x14CFFA4 Offset: 0x14CFFA4 VA: 0x14CFFA4
	private bool CanWriteNativeWidget(UIWidget widget) { }

	// RVA: 0x14D005C Offset: 0x14D005C VA: 0x14D005C
	private UIDrawCall.NativeMeshValidationError ValidateNativeGeometryInput(BetterList<UIWidget> widgets, int start, int end, int expectedWidgetCount, int expectedVertexCount, out UIWidget invalidWidget, out int actualWidgetCount, out int actualVertexCount, out bool hasUV2, out bool hasUV3) { }

	// RVA: 0x14D0350 Offset: 0x14D0350 VA: 0x14D0350
	private static UIDrawCall.NativeMeshValidationError ValidateNativeVertexCount(int vertexCount) { }

	// RVA: 0x14D0374 Offset: 0x14D0374 VA: 0x14D0374
	private UIDrawCall.NativeMeshInput CollectNativeGeometryInput(BetterList<UIWidget> widgets) { }

	// RVA: 0x14D073C Offset: 0x14D073C VA: 0x14D073C
	private void ClearNativeGeometry() { }

	// RVA: 0x14D0858 Offset: 0x14D0858 VA: 0x14D0858
	private void HandleNativeGeometryValidationFailure(UIDrawCall.NativeMeshValidationError error, UIWidget invalidWidget, int expectedWidgetCount, int actualWidgetCount, int expectedVertexCount, int actualVertexCount) { }

	// RVA: 0x14D08F4 Offset: 0x14D08F4 VA: 0x14D08F4
	private void LogNativeGeometryValidationError(UIDrawCall.NativeMeshValidationError error, UIWidget invalidWidget, int expectedWidgetCount, int actualWidgetCount, int expectedVertexCount, int actualVertexCount) { }

	// RVA: 0x14D1270 Offset: 0x14D1270 VA: 0x14D1270
	private static bool HasInvalidAABB(Bounds bounds) { }

	// RVA: 0x14D12A4 Offset: 0x14D12A4 VA: 0x14D12A4
	internal bool UpdateGeometryNativeFromPanelWidgets(BetterList<UIWidget> widgets, bool generateNormals) { }

	// RVA: 0x14D1F14 Offset: 0x14D1F14 VA: 0x14D1F14
	internal void UpdateGeometryNative(BetterList<UIWidget> widgets, int start, int end, int widgetCount, int vertexCount, bool generateNormals) { }

	// RVA: 0x14D13A4 Offset: 0x14D13A4 VA: 0x14D13A4
	private void UpdateGeometryNativeValidated(BetterList<UIWidget> widgets, int start, int end, int widgetCount, int vertexCount, int actualWidgetCount, bool generateNormals, bool hasUV2, bool hasUV3) { }

	// RVA: 0x14D10F0 Offset: 0x14D10F0 VA: 0x14D10F0
	private void EnsureRendererAndUpdateMaterials() { }

	// RVA: 0x14D0F50 Offset: 0x14D0F50 VA: 0x14D0F50
	private void ReleaseLegacyGeometryBuffers() { }

	// RVA: 0x14D21A0 Offset: 0x14D21A0 VA: 0x14D21A0
	private static void InitCachedIndexBuffers() { }

	// RVA: 0x14D2764 Offset: 0x14D2764 VA: 0x14D2764
	private static void InitCachedIndexBuffer(int vertexCount, int indexCount) { }

	// RVA: 0x14CF894 Offset: 0x14CF894 VA: 0x14CF894
	private int[] GenerateCachedIndexBuffer(int vertexCount, int indexCount) { }

	// RVA: 0x14CF3B8 Offset: 0x14CF3B8 VA: 0x14CF3B8
	private void EnsureIndexBufferLength(int vertexCount, int indexCount) { }

	// RVA: 0x14D29BC Offset: 0x14D29BC VA: 0x14D29BC Slot: 4
	private void IOnWillRenderObjectInterface.OnWillRenderObject() { }

	// RVA: 0x14D29C0 Offset: 0x14D29C0 VA: 0x14D29C0
	internal void OnWillRenderObject() { }

	// RVA: 0x14D3098 Offset: 0x14D3098 VA: 0x14D3098
	private void AllocClipParamCache() { }

	// RVA: 0x14D3184 Offset: 0x14D3184 VA: 0x14D3184
	private void SetClipping(int index, Vector4 cr, Vector2 soft, float angle) { }

	// RVA: 0x14D358C Offset: 0x14D358C VA: 0x14D358C
	private void Awake() { }

	// RVA: 0x14D3934 Offset: 0x14D3934 VA: 0x14D3934
	private void OnEnable() { }

	// RVA: 0x14D3A94 Offset: 0x14D3A94 VA: 0x14D3A94
	private void OnDisable() { }

	// RVA: 0x14D3CD4 Offset: 0x14D3CD4 VA: 0x14D3CD4
	private void OnDestroy() { }

	// RVA: 0x14D3D4C Offset: 0x14D3D4C VA: 0x14D3D4C
	public void Suspend() { }

	// RVA: 0x14D3E74 Offset: 0x14D3E74 VA: 0x14D3E74
	public void Resume() { }

	// RVA: 0x14D4094 Offset: 0x14D4094 VA: 0x14D4094
	public static UIDrawCall Create(UIPanel panel, Material mat, Texture tex, Shader shader) { }

	// RVA: 0x14D4114 Offset: 0x14D4114 VA: 0x14D4114
	private static UIDrawCall Create(string name, UIPanel pan, Material mat, Texture tex, Shader shader) { }

	// RVA: 0x14D44A8 Offset: 0x14D44A8 VA: 0x14D44A8
	private static UIDrawCall Create(string name) { }

	// RVA: 0x14D46D4 Offset: 0x14D46D4 VA: 0x14D46D4
	public static void ClearAll() { }

	// RVA: 0x14D4A0C Offset: 0x14D4A0C VA: 0x14D4A0C
	public static void ReleaseAll() { }

	// RVA: 0x14D4A7C Offset: 0x14D4A7C VA: 0x14D4A7C
	public static void ReleaseInactive() { }

	// RVA: 0x14D4CD4 Offset: 0x14D4CD4 VA: 0x14D4CD4
	public static int Count(UIPanel panel) { }

	// RVA: 0x14D4E00 Offset: 0x14D4E00 VA: 0x14D4E00
	public static void Destroy(UIDrawCall dc) { }

	// RVA: 0x14D5174 Offset: 0x14D5174 VA: 0x14D5174
	private static void CheckAndDestroyInactiveMeshes() { }

	// RVA: 0x14D548C Offset: 0x14D548C VA: 0x14D548C
	private void CheckAndDestroyInactiveMesh() { }

	// RVA: 0x14D56D4 Offset: 0x14D56D4 VA: 0x14D56D4
	public void .ctor() { }

	// RVA: 0x14D591C Offset: 0x14D591C VA: 0x14D591C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Clipping // TypeDefIndex: 41643
{

	// Fields
	public int value__; // 0x0
	public const UIDrawCall.Clipping None = 0;
	public const UIDrawCall.Clipping TextureMask = 1;
	public const UIDrawCall.Clipping SoftClip = 3;
	public const UIDrawCall.Clipping ConstrainButDontClip = 4;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnRenderCallback : MulticastDelegate // TypeDefIndex: 41644
{

	// Methods

	// RVA: 0x14D5F50 Offset: 0x14D5F50 VA: 0x14D5F50
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14D6074 Offset: 0x14D6074 VA: 0x14D6074 Slot: 13
	public virtual void Invoke(Material mat);

	// RVA: 0x14D6088 Offset: 0x14D6088 VA: 0x14D6088 Slot: 14
	public virtual IAsyncResult BeginInvoke(Material mat, AsyncCallback callback, object object);

	// RVA: 0x14D60D8 Offset: 0x14D60D8 VA: 0x14D60D8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct NativeMeshWriter // TypeDefIndex: 41645
{

	// Fields
	private readonly byte* mHotDataPtr; // 0x0
	private readonly byte* mColdDataPtr; // 0x8
	private NativeArray<ushort> mIndexData; // 0x10
	private readonly int mHotStride; // 0x20
	private readonly int mColdStride; // 0x24
	private readonly bool mHasNormals; // 0x28
	private readonly bool mHasTangents; // 0x29
	private readonly bool mHasUV2; // 0x2A
	private readonly bool mHasUV3; // 0x2B

	// Methods

	// RVA: 0x14D201C Offset: 0x14D201C VA: 0x14D201C
	public void .ctor(NativeArray<byte> hotData, NativeArray<byte> coldData, NativeArray<ushort> indexData, int hotStride, int coldStride, bool hasNormals, bool hasTangents, bool hasUV2, bool hasUV3) { }

	// RVA: 0x14D623C Offset: 0x14D623C VA: 0x14D623C
	public void WriteVertexVUC(int index, Vector3 position, Vector2 uv0, Color color) { }

	// RVA: 0x14D628C Offset: 0x14D628C VA: 0x14D628C
	public void WriteVertex(int index, Vector3 position, Vector2 uv0, Color color, Vector3 normal, Vector4 tangent, Vector4 uv2, Vector4 uv3) { }

	// RVA: 0x14D2108 Offset: 0x14D2108 VA: 0x14D2108
	public void WriteQuadIndices(int vertexCount) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private enum NativeMeshValidationError // TypeDefIndex: 41646
{

	// Fields
	public int value__; // 0x0
	public const UIDrawCall.NativeMeshValidationError None = 0;
	public const UIDrawCall.NativeMeshValidationError VertexCountMismatch = 1;
	public const UIDrawCall.NativeMeshValidationError EmptyOrNonQuadVertexCount = 2;
	public const UIDrawCall.NativeMeshValidationError TooManyVertices = 3;
	public const UIDrawCall.NativeMeshValidationError UV0TooShort = 4;
	public const UIDrawCall.NativeMeshValidationError NoColors = 5;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private struct NativeMeshInput // TypeDefIndex: 41647
{

	// Fields
	public int start; // 0x0
	public int end; // 0x4
	public int widgetCount; // 0x8
	public int vertexCount; // 0xC
	public bool hasUV2; // 0x10
	public bool hasUV3; // 0x11
	public UIWidget invalidWidget; // 0x18
	public UIDrawCall.NativeMeshValidationError validationError; // 0x20
	public UIDrawCall.OnRenderCallback onRender; // 0x28
}
