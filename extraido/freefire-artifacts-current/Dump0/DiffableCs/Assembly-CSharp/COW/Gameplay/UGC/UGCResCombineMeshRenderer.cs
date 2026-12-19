// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResCombineMeshRenderer : UGCResource // TypeDefIndex: 33305
{

	// Fields
	private EEFFPNNLOKB m_resRendererData; // 0x50
	private List<UGCResCombineMeshRenderer.RendererInfo> m_rendererInfoList; // 0x58
	private List<UGCResCombineMeshRenderer.FFItemColData> m_cacheFFItemObjectForCol; // 0x60
	private List<UGCResCombineMeshRenderer.CombinedRendererInfo> m_combinedRenderers; // 0x68
	private UGCResCombineMeshRenderer.FFItemCustomData[] m_ffItemDataList; // 0x70
	private UGCCombineBatchRendererImpl.BatchResult m_batchResult; // 0x78
	private static string ImGameObjectName; // 0x0
	private Object m_unityObject; // 0x80

	// Properties
	public EEFFPNNLOKB ResRendererData { get; set; }

	// Methods

	// RVA: 0x58FBE94 Offset: 0x58FBE94 VA: 0x58FBE94
	public EEFFPNNLOKB get_ResRendererData() { }

	// RVA: 0x58FBEF4 Offset: 0x58FBEF4 VA: 0x58FBEF4
	public void set_ResRendererData(EEFFPNNLOKB value) { }

	// RVA: 0x58FBF64 Offset: 0x58FBF64 VA: 0x58FBF64
	private void ClearOtherResDependence() { }

	// RVA: 0x58FC184 Offset: 0x58FC184 VA: 0x58FC184
	private void OnMeshChanged(UGCResource res) { }

	// RVA: 0x58FC2DC Offset: 0x58FC2DC VA: 0x58FC2DC Slot: 11
	protected override void AfterOneDependLoaded() { }

	// RVA: 0x58FC478 Offset: 0x58FC478 VA: 0x58FC478
	private void AddFFItemToRendererInfo(OBDEOLCJFDJ info, UGCResCombineMeshRenderer.FFItemCustomData customData) { }

	// RVA: 0x58FCCE0 Offset: 0x58FCCE0 VA: 0x58FCCE0
	private void onUGCMaterialAllTextureLoaded(bool v) { }

	// RVA: 0x58FCD58 Offset: 0x58FCD58 VA: 0x58FCD58 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x58FDA6C Offset: 0x58FDA6C VA: 0x58FDA6C
	private Color Int2Color(int c) { }

	// RVA: 0x58FD684 Offset: 0x58FD684 VA: 0x58FD684
	private void PrepareFFItemTexture(OBDEOLCJFDJ info, UGCResCombineMeshRenderer.FFItemCustomData ffItemCustomData) { }

	// RVA: 0x58FC360 Offset: 0x58FC360 VA: 0x58FC360
	private void InitFFItemAfterAllLoaded() { }

	// RVA: 0x58FDB14 Offset: 0x58FDB14 VA: 0x58FDB14
	private void BuildBatchResult() { }

	// RVA: 0x58FDF94 Offset: 0x58FDF94 VA: 0x58FDF94
	public void BuildGameObject(GameObject obj) { }

	// RVA: 0x58FE808 Offset: 0x58FE808 VA: 0x58FE808
	public GameObject Instantiate() { }

	// RVA: 0x58FE944 Offset: 0x58FE944 VA: 0x58FE944 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x58FE9BC Offset: 0x58FE9BC VA: 0x58FE9BC Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x58FC1F8 Offset: 0x58FC1F8 VA: 0x58FC1F8
	private void UpdateInstantiateGameObject() { }

	// RVA: 0x58FEA58 Offset: 0x58FEA58 VA: 0x58FEA58
	public void .ctor() { }

	// RVA: 0x58FEA60 Offset: 0x58FEA60 VA: 0x58FEA60
	private static void .cctor() { }

	// RVA: 0x58FEACC Offset: 0x58FEACC VA: 0x58FEACC
	public void <>iFixBaseProxy_AfterOneDependLoaded() { }

	// RVA: 0x58FEAD4 Offset: 0x58FEAD4 VA: 0x58FEAD4
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x58FEADC Offset: 0x58FEADC VA: 0x58FEADC
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x58FEAE4 Offset: 0x58FEAE4 VA: 0x58FEAE4
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RendererInfo // TypeDefIndex: 33297
{

	// Fields
	public UGCMesh ugcMesh; // 0x10
	public UGCMaterial[] ugcMaterials; // 0x18
	public UGCMesh[] m_cacheColMesh; // 0x20
	public OBDEOLCJFDJ data; // 0x28
	public MaterialPropertyBlock m_mpb; // 0x30
	public Dictionary<string, Texture2D> m_customTexture; // 0x38
	public Mesh sharedMesh; // 0x40
	public Material[] sharedMaterials; // 0x48
	public Vector3 lossyScale; // 0x50
	public Matrix4x4 localToBatchMatrix; // 0x5C

	// Methods

	// RVA: 0x58FCCD8 Offset: 0x58FCCD8 VA: 0x58FCCD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FFItemColData // TypeDefIndex: 33298
{

	// Fields
	public GameObject m_cacheGO; // 0x10
	public OBDEOLCJFDJ data; // 0x18

	// Methods

	// RVA: 0x58FCCD0 Offset: 0x58FCCD0 VA: 0x58FCCD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CombinedRendererInfo // TypeDefIndex: 33299
{

	// Fields
	public Mesh mesh; // 0x10
	public Material[] materials; // 0x18

	// Methods

	// RVA: 0x58FEAEC Offset: 0x58FEAEC VA: 0x58FEAEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FFItemCustomData // TypeDefIndex: 33300
{

	// Fields
	public Texture2D mainTexture; // 0x10
	public bool useOriginMainTexture; // 0x18
	public Texture2D frameTexture; // 0x20
	public bool useOriginFrameTexture; // 0x28
	public Color mainColor; // 0x2C
	public Color frameColor; // 0x3C

	// Methods

	// RVA: 0x58FD67C Offset: 0x58FD67C VA: 0x58FD67C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 33301
{

	// Fields
	public UGCResCombineMeshRenderer.RendererInfo rendererInfo; // 0x10
	public UGCResCombineMeshRenderer <>4__this; // 0x18

	// Methods

	// RVA: 0x58FDA54 Offset: 0x58FDA54 VA: 0x58FDA54
	public void .ctor() { }

	// RVA: 0x58FEAF4 Offset: 0x58FEAF4 VA: 0x58FEAF4
	internal void <LoadFromData>b__0(bool succ, UGCMesh resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_1 // TypeDefIndex: 33302
{

	// Fields
	public int cacheIndex; // 0x10
	public UGCResCombineMeshRenderer.<>c__DisplayClass15_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x58FDA5C Offset: 0x58FDA5C VA: 0x58FDA5C
	public void .ctor() { }

	// RVA: 0x58FEBA0 Offset: 0x58FEBA0 VA: 0x58FEBA0
	internal void <LoadFromData>b__1(bool succ, UGCMaterial resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_2 // TypeDefIndex: 33303
{

	// Fields
	public int cacheIndex; // 0x10
	public UGCResCombineMeshRenderer.<>c__DisplayClass15_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x58FDA64 Offset: 0x58FDA64 VA: 0x58FDA64
	public void .ctor() { }

	// RVA: 0x58FED40 Offset: 0x58FED40 VA: 0x58FED40
	internal void <LoadFromData>b__2(bool succ, UGCMesh resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 33304
{

	// Fields
	public UGCResCombineMeshRenderer.FFItemCustomData ffItemCustomData; // 0x10
	public UGCResCombineMeshRenderer <>4__this; // 0x18

	// Methods

	// RVA: 0x58FDB0C Offset: 0x58FDB0C VA: 0x58FDB0C
	public void .ctor() { }

	// RVA: 0x58FEDF0 Offset: 0x58FEDF0 VA: 0x58FEDF0
	internal void <PrepareFFItemTexture>b__0(bool succ, bool isReloaded, Texture2D tex) { }

	// RVA: 0x58FEE40 Offset: 0x58FEE40 VA: 0x58FEE40
	internal void <PrepareFFItemTexture>b__1(bool succ, bool isReloaded, Texture2D tex) { }
}
