// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCCombineBatchRendererImpl // TypeDefIndex: 33319
{

	// Fields
	private Dictionary<int, Texture> m_TempProperty2Texture; // 0x10
	private UGCCombineBatchRendererImpl.BatchResult m_batchResult; // 0x18
	private Dictionary<string, UGCCombineBatchRendererImpl.ICombineShader> m_Name2ShaderConverter; // 0x20
	private UGCCombineBatchRendererImpl.Shader_Origin m_originShader; // 0x28

	// Methods

	// RVA: 0x58FDCFC Offset: 0x58FDCFC VA: 0x58FDCFC
	public UGCCombineBatchRendererImpl.BatchResult GenerateCombine(List<UGCResCombineMeshRenderer.RendererInfo> rendererInfoList) { }

	// RVA: 0x58FF040 Offset: 0x58FF040 VA: 0x58FF040
	private void LazyInitShader() { }

	// RVA: 0x58FFEB0 Offset: 0x58FFEB0 VA: 0x58FFEB0
	public UGCCombineBatchRendererImpl.Shader_Origin GetShaderOrigin() { }

	// RVA: 0x58FFF10 Offset: 0x58FFF10 VA: 0x58FFF10
	public UGCCombineBatchRendererImpl.ICombineShader GetCombineShader(Material mat) { }

	// RVA: 0x58FDBEC Offset: 0x58FDBEC VA: 0x58FDBEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ICombineShader // TypeDefIndex: 33306
{

	// Fields
	public Shader ShaderCombined; // 0x10
	[CompilerGenerated]
	private bool <NeedNormal>k__BackingField; // 0x18
	[CompilerGenerated]
	private bool <NeedColor>k__BackingField; // 0x19
	[CompilerGenerated]
	private bool <NeedTangent>k__BackingField; // 0x1A
	[CompilerGenerated]
	private bool <NeedTexCoord1>k__BackingField; // 0x1B
	public bool DisableTexCoordAsTRS; // 0x1C

	// Properties
	public bool NeedNormal { get; set; }
	public bool NeedColor { get; set; }
	public bool NeedTangent { get; set; }
	public bool NeedTexCoord1 { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5900230 Offset: 0x5900230 VA: 0x5900230
	public bool get_NeedNormal() { }

	[CompilerGenerated]
	// RVA: 0x5900238 Offset: 0x5900238 VA: 0x5900238
	protected void set_NeedNormal(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5900240 Offset: 0x5900240 VA: 0x5900240
	public bool get_NeedColor() { }

	[CompilerGenerated]
	// RVA: 0x5900248 Offset: 0x5900248 VA: 0x5900248
	protected void set_NeedColor(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5900250 Offset: 0x5900250 VA: 0x5900250
	public bool get_NeedTangent() { }

	[CompilerGenerated]
	// RVA: 0x5900258 Offset: 0x5900258 VA: 0x5900258
	protected void set_NeedTangent(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5900260 Offset: 0x5900260 VA: 0x5900260
	public bool get_NeedTexCoord1() { }

	[CompilerGenerated]
	// RVA: 0x5900268 Offset: 0x5900268 VA: 0x5900268
	protected void set_NeedTexCoord1(bool value) { }

	// RVA: 0x5900270 Offset: 0x5900270 VA: 0x5900270 Slot: 4
	public virtual void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x59002F0 Offset: 0x59002F0 VA: 0x59002F0
	protected float GetFloat(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, int propertyID) { }

	// RVA: 0x59003C8 Offset: 0x59003C8 VA: 0x59003C8
	protected int GetInt(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, int propertyID) { }

	// RVA: 0x590049C Offset: 0x590049C VA: 0x590049C
	protected Vector4 GetVector(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, int propertyID) { }

	// RVA: 0x5900624 Offset: 0x5900624 VA: 0x5900624
	protected Color GetColor(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, int propertyID) { }

	// RVA: -1 Offset: -1
	public static void FillVertexAttrib<T>(UGCCombineBatchRendererImpl.BatchInst batchInst, List<T> dstArray, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A02D80 Offset: 0x7A02D80 VA: 0x7A02D80
	|-UGCCombineBatchRendererImpl.ICombineShader.FillVertexAttrib<Vector4>
	|
	|-RVA: 0x7A02E60 Offset: 0x7A02E60 VA: 0x7A02E60
	|-UGCCombineBatchRendererImpl.ICombineShader.FillVertexAttrib<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5900724 Offset: 0x5900724 VA: 0x5900724
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Shader_Origin : UGCCombineBatchRendererImpl.ICombineShader // TypeDefIndex: 33307
{

	// Methods

	// RVA: 0x59000A8 Offset: 0x59000A8 VA: 0x59000A8
	public void .ctor() { }

	// RVA: 0x590072C Offset: 0x590072C VA: 0x590072C Slot: 4
	public override void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x59000D8 Offset: 0x59000D8 VA: 0x59000D8
	public void RefreshVertexStreamByMaterial(Material mat) { }

	// RVA: 0x59007AC Offset: 0x59007AC VA: 0x59007AC
	public void <>iFixBaseProxy_FillMaterialProperty(UGCCombineBatchRendererImpl.Batch P0, UGCCombineBatchRendererImpl.BatchResult P1, UGCCombineBatchRendererImpl.BatchInst P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Shader_DiffuseColor : UGCCombineBatchRendererImpl.ICombineShader // TypeDefIndex: 33308
{

	// Fields
	private static readonly int k_BrightnessID; // 0x0
	private static readonly int k_ColorID; // 0x4
	private static readonly int k_LightingOnLowID; // 0x8

	// Methods

	// RVA: 0x58FF68C Offset: 0x58FF68C VA: 0x58FF68C
	public void .ctor() { }

	// RVA: 0x590082C Offset: 0x590082C VA: 0x590082C Slot: 4
	public override void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x59009B8 Offset: 0x59009B8 VA: 0x59009B8
	private static void .cctor() { }

	// RVA: 0x5900A8C Offset: 0x5900A8C VA: 0x5900A8C
	public void <>iFixBaseProxy_FillMaterialProperty(UGCCombineBatchRendererImpl.Batch P0, UGCCombineBatchRendererImpl.BatchResult P1, UGCCombineBatchRendererImpl.BatchInst P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Shader_DiffuseColorUGC : UGCCombineBatchRendererImpl.ICombineShader // TypeDefIndex: 33309
{

	// Fields
	private static readonly int k_BrightnessID; // 0x0
	private static readonly int k_ColorID; // 0x4
	private static readonly int k_LightingOnLowID; // 0x8
	private static readonly int k_MainTex_STID; // 0xC

	// Methods

	// RVA: 0x58FFC78 Offset: 0x58FFC78 VA: 0x58FFC78
	public void .ctor() { }

	// RVA: 0x5900B0C Offset: 0x5900B0C VA: 0x5900B0C Slot: 4
	public override void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x5900D08 Offset: 0x5900D08 VA: 0x5900D08
	private static void .cctor() { }

	// RVA: 0x5900E08 Offset: 0x5900E08 VA: 0x5900E08
	public void <>iFixBaseProxy_FillMaterialProperty(UGCCombineBatchRendererImpl.Batch P0, UGCCombineBatchRendererImpl.BatchResult P1, UGCCombineBatchRendererImpl.BatchInst P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Shader_BumpDiffuse : UGCCombineBatchRendererImpl.ICombineShader // TypeDefIndex: 33310
{

	// Fields
	private static readonly int k_MainTex_STID; // 0x0
	private static readonly int k_BumpMap_STID; // 0x4

	// Methods

	// RVA: 0x58FFA38 Offset: 0x58FFA38 VA: 0x58FFA38
	public void .ctor() { }

	// RVA: 0x58FFB74 Offset: 0x58FFB74 VA: 0x58FFB74
	public void .ctor(ResourceID combineShader) { }

	// RVA: 0x5900E88 Offset: 0x5900E88 VA: 0x5900E88 Slot: 4
	public override void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x5901044 Offset: 0x5901044 VA: 0x5901044
	private static void .cctor() { }

	// RVA: 0x59010E4 Offset: 0x59010E4 VA: 0x59010E4
	public void <>iFixBaseProxy_FillMaterialProperty(UGCCombineBatchRendererImpl.Batch P0, UGCCombineBatchRendererImpl.BatchResult P1, UGCCombineBatchRendererImpl.BatchInst P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Shader_BumpSpecular : UGCCombineBatchRendererImpl.ICombineShader // TypeDefIndex: 33311
{

	// Fields
	private static readonly int k_DiffuseIntensityID; // 0x0
	private static readonly int k_SpecularIntensityID; // 0x4
	private static readonly int k_SpecularColorID; // 0x8
	private static readonly int k_ShininessID; // 0xC
	private static readonly int k_MainTex_STID; // 0x10
	private static readonly int k_BumpMap_STID; // 0x14

	// Methods

	// RVA: 0x58FF900 Offset: 0x58FF900 VA: 0x58FF900
	public void .ctor() { }

	// RVA: 0x58FFDB0 Offset: 0x58FFDB0 VA: 0x58FFDB0
	public void .ctor(ResourceID combineShader) { }

	// RVA: 0x5901164 Offset: 0x5901164 VA: 0x5901164 Slot: 4
	public override void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x5901400 Offset: 0x5901400 VA: 0x5901400
	private static void .cctor() { }

	// RVA: 0x5901560 Offset: 0x5901560 VA: 0x5901560
	public void <>iFixBaseProxy_FillMaterialProperty(UGCCombineBatchRendererImpl.Batch P0, UGCCombineBatchRendererImpl.BatchResult P1, UGCCombineBatchRendererImpl.BatchInst P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Shader_DiffuseColorSphereTilling : UGCCombineBatchRendererImpl.ICombineShader // TypeDefIndex: 33312
{

	// Fields
	private static readonly int k_BrightnessID; // 0x0
	private static readonly int k_LightingOnLowID; // 0x4
	private static readonly int k_ColorID; // 0x8

	// Methods

	// RVA: 0x58FF558 Offset: 0x58FF558 VA: 0x58FF558
	public void .ctor() { }

	// RVA: 0x59015E0 Offset: 0x59015E0 VA: 0x59015E0 Slot: 4
	public override void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x59017DC Offset: 0x59017DC VA: 0x59017DC
	private static void .cctor() { }

	// RVA: 0x59018B0 Offset: 0x59018B0 VA: 0x59018B0
	public void <>iFixBaseProxy_FillMaterialProperty(UGCCombineBatchRendererImpl.Batch P0, UGCCombineBatchRendererImpl.BatchResult P1, UGCCombineBatchRendererImpl.BatchInst P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Shader_DiffuseColorTilling : UGCCombineBatchRendererImpl.ICombineShader // TypeDefIndex: 33313
{

	// Fields
	private static readonly int k_BrightnessID; // 0x0
	private static readonly int k_LightingOnLowID; // 0x4
	private static readonly int k_ColorID; // 0x8
	private static readonly int k_FrameColorID; // 0xC
	private static readonly int k_FrameWidthID; // 0x10

	// Methods

	// RVA: 0x58FF424 Offset: 0x58FF424 VA: 0x58FF424
	public void .ctor() { }

	// RVA: 0x5901930 Offset: 0x5901930 VA: 0x5901930 Slot: 4
	public override void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x5901C9C Offset: 0x5901C9C VA: 0x5901C9C
	private static void .cctor() { }

	// RVA: 0x5901DD0 Offset: 0x5901DD0 VA: 0x5901DD0
	public void <>iFixBaseProxy_FillMaterialProperty(UGCCombineBatchRendererImpl.Batch P0, UGCCombineBatchRendererImpl.BatchResult P1, UGCCombineBatchRendererImpl.BatchInst P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Shader_ReflectionBlinnPhong_UGCPainter : UGCCombineBatchRendererImpl.ICombineShader // TypeDefIndex: 33314
{

	// Methods

	// RVA: 0x58FF7C4 Offset: 0x58FF7C4 VA: 0x58FF7C4
	public void .ctor() { }

	// RVA: 0x5901E50 Offset: 0x5901E50 VA: 0x5901E50 Slot: 4
	public override void FillMaterialProperty(UGCCombineBatchRendererImpl.Batch batch, UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x5901F5C Offset: 0x5901F5C VA: 0x5901F5C
	public void <>iFixBaseProxy_FillMaterialProperty(UGCCombineBatchRendererImpl.Batch P0, UGCCombineBatchRendererImpl.BatchResult P1, UGCCombineBatchRendererImpl.BatchInst P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BatchInst // TypeDefIndex: 33315
{

	// Fields
	public int meshIndex; // 0x10
	public int subMeshIndex; // 0x14
	public UGCCombineBatchRendererImpl.SourceMeshInst meshInst; // 0x18
	public int[] originSubMeshTriangles; // 0x20
	public MaterialPropertyBlock mpb; // 0x28
	public Material instMaterial; // 0x30

	// Methods

	// RVA: 0x5901FDC Offset: 0x5901FDC VA: 0x5901FDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Batch // TypeDefIndex: 33316
{

	// Fields
	public Material sharedMaterial; // 0x10
	public Material originMaterial; // 0x18
	public string shaderName; // 0x20
	public string textureKey; // 0x28
	public List<UGCCombineBatchRendererImpl.BatchInst> combineInstances; // 0x30
	public UGCCombineBatchRendererImpl.ICombineShader combineShader; // 0x38
	public int[] resultSubMeshTriangles; // 0x40
	public bool IsNeedNormal; // 0x48
	public bool IsNeedColor; // 0x49
	public bool IsNeedTangent; // 0x4A
	public bool IsNeedMaterialPropertyAsUV; // 0x4B

	// Methods

	// RVA: 0x5901FE4 Offset: 0x5901FE4 VA: 0x5901FE4
	public void CreateWithOriginMaterial(Material mat, Dictionary<string, Texture2D> textures, UGCCombineBatchRendererImpl impl) { }

	// RVA: 0x58FEE90 Offset: 0x58FEE90 VA: 0x58FEE90
	public void AddBatchInst(int meshIndex, int subMeshIndex, UGCCombineBatchRendererImpl.SourceMeshInst meshInst, MaterialPropertyBlock mpb, Material instMaterial) { }

	// RVA: 0x5902630 Offset: 0x5902630 VA: 0x5902630
	public void BuildResultTriangles(UGCCombineBatchRendererImpl.BatchResult result) { }

	// RVA: 0x59029D8 Offset: 0x59029D8 VA: 0x59029D8
	public void FillAllNeedVertex(UGCCombineBatchRendererImpl.BatchResult result, UGCCombineBatchRendererImpl.SourceMeshInst meshInst, UGCCombineBatchRendererImpl.BatchInst batchInst) { }

	// RVA: 0x5902C9C Offset: 0x5902C9C VA: 0x5902C9C
	public void ClearMemory() { }

	// RVA: 0x5902D8C Offset: 0x5902D8C VA: 0x5902D8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SourceMeshInst // TypeDefIndex: 33317
{

	// Fields
	public Mesh mesh; // 0x10
	public Matrix4x4 localToBatchMatrix; // 0x18
	public Vector3 lossyScale; // 0x58
	public int startVertexIndexInBatch; // 0x64

	// Methods

	// RVA: 0x5902E18 Offset: 0x5902E18 VA: 0x5902E18
	public void FillPosList(Vector3[] srcDataList, Vector3[] dstDataList) { }

	// RVA: 0x5902F30 Offset: 0x5902F30 VA: 0x5902F30
	public void FillNormalList(Vector3[] srcDataList, Vector3[] dstDataList, int vertexCount) { }

	// RVA: -1 Offset: -1
	public void FillList<T>(T[] srcDataList, T[] dstDataList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A03074 Offset: 0x7A03074 VA: 0x7A03074
	|-UGCCombineBatchRendererImpl.SourceMeshInst.FillList<Color32>
	|
	|-RVA: 0x7A030D8 Offset: 0x7A030D8 VA: 0x7A030D8
	|-UGCCombineBatchRendererImpl.SourceMeshInst.FillList<Vector2>
	|
	|-RVA: 0x7A0320C Offset: 0x7A0320C VA: 0x7A0320C
	|-UGCCombineBatchRendererImpl.SourceMeshInst.FillList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5903364 Offset: 0x5903364 VA: 0x5903364
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BatchResult // TypeDefIndex: 33318
{

	// Fields
	public Mesh batchMesh; // 0x10
	public List<UGCCombineBatchRendererImpl.Batch> batches; // 0x18
	public List<UGCCombineBatchRendererImpl.SourceMeshInst> meshInsts; // 0x20
	public int vertexCount; // 0x28
	private Vector3[] m_VertexPos; // 0x30
	private Color32[] m_VertexColor; // 0x38
	private Vector3[] m_VertexNormal; // 0x40
	private Vector4[] m_VertexTangent; // 0x48
	private Vector2[] m_VertexTexCoord0; // 0x50
	private List<Vector4> m_VertexTexCoord1; // 0x58
	private List<Vector4> m_VertexTexCoord2; // 0x60
	private List<Vector4> m_VertexTexCoord3; // 0x68
	private List<Vector4> m_VertexTexCoord4; // 0x70
	private List<Vector4> m_VertexTexCoord5; // 0x78
	private List<Vector4> m_VertexTexCoord6; // 0x80
	private List<Vector4> m_VertexTexCoord7; // 0x88

	// Properties
	public Vector3[] VertexPos { get; }
	public Color32[] VertexColor { get; }
	public Vector3[] VertexNormal { get; }
	public Vector4[] VertexTangent { get; }
	public Vector2[] VertexTexCoord0 { get; }
	public List<Vector4> VertexTexCoord1 { get; }
	public List<Vector4> VertexTexCoord2 { get; }
	public List<Vector4> VertexTexCoord3 { get; }
	public List<Vector4> VertexTexCoord4 { get; }
	public List<Vector4> VertexTexCoord5 { get; }
	public List<Vector4> VertexTexCoord6 { get; }
	public List<Vector4> VertexTexCoord7 { get; }

	// Methods

	// RVA: 0x5903374 Offset: 0x5903374 VA: 0x5903374
	public Vector3[] get_VertexPos() { }

	// RVA: 0x5903430 Offset: 0x5903430 VA: 0x5903430
	public Color32[] get_VertexColor() { }

	// RVA: 0x5903524 Offset: 0x5903524 VA: 0x5903524
	public Vector3[] get_VertexNormal() { }

	// RVA: 0x59035E0 Offset: 0x59035E0 VA: 0x59035E0
	public Vector4[] get_VertexTangent() { }

	// RVA: 0x590369C Offset: 0x590369C VA: 0x590369C
	public Vector2[] get_VertexTexCoord0() { }

	// RVA: 0x5903758 Offset: 0x5903758 VA: 0x5903758
	public List<Vector4> get_VertexTexCoord1() { }

	// RVA: 0x5903958 Offset: 0x5903958 VA: 0x5903958
	public List<Vector4> get_VertexTexCoord2() { }

	// RVA: 0x5903B58 Offset: 0x5903B58 VA: 0x5903B58
	public List<Vector4> get_VertexTexCoord3() { }

	// RVA: 0x5903D58 Offset: 0x5903D58 VA: 0x5903D58
	public List<Vector4> get_VertexTexCoord4() { }

	// RVA: 0x5903F58 Offset: 0x5903F58 VA: 0x5903F58
	public List<Vector4> get_VertexTexCoord5() { }

	// RVA: 0x5904158 Offset: 0x5904158 VA: 0x5904158
	public List<Vector4> get_VertexTexCoord6() { }

	// RVA: 0x5904358 Offset: 0x5904358 VA: 0x5904358
	public List<Vector4> get_VertexTexCoord7() { }

	// RVA: 0x5904558 Offset: 0x5904558 VA: 0x5904558
	public void BuildBatch() { }

	// RVA: 0x5904C5C Offset: 0x5904C5C VA: 0x5904C5C
	private void ClearMemory() { }

	// RVA: 0x5904DF8 Offset: 0x5904DF8 VA: 0x5904DF8
	public int AddMesh(Mesh mesh, Matrix4x4 localToBatchMatrix, Vector3 lossyScale, out UGCCombineBatchRendererImpl.SourceMeshInst meshInst) { }

	// RVA: 0x5905070 Offset: 0x5905070 VA: 0x5905070
	public UGCCombineBatchRendererImpl.Batch GetBatch(Material originMaterial, bool useOriginMaterialAsKey, Dictionary<string, Texture2D> textures, UGCCombineBatchRendererImpl impl) { }

	// RVA: 0x5905548 Offset: 0x5905548 VA: 0x5905548
	public void .ctor() { }
}
