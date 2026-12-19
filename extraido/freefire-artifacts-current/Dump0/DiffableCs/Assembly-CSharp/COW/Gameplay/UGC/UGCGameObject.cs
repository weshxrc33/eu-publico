// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCGameObject : UGCResource // TypeDefIndex: 33281
{

	// Fields
	private UGCMesh mesh; // 0x50
	private UGCMaterial[] materials; // 0x58
	private UGCMesh[] m_cacheColMesh; // 0x60
	private OOLAACNCNLH m_resSceneMeshData; // 0x68
	private UGCGameObject m_abResGameObject; // 0x70
	private string[] m_skinnedMeshBones; // 0x78
	private string[] m_dependencies; // 0x80
	private static string ImGameObjectName; // 0x0
	private Object m_unityObject; // 0x88

	// Properties
	public bool IsUnityObject { get; }
	public OOLAACNCNLH SceneMesh { get; set; }

	// Methods

	// RVA: 0x58F1C5C Offset: 0x58F1C5C VA: 0x58F1C5C
	public bool get_IsUnityObject() { }

	// RVA: 0x58F1D10 Offset: 0x58F1D10 VA: 0x58F1D10
	public OOLAACNCNLH get_SceneMesh() { }

	// RVA: 0x58F1D70 Offset: 0x58F1D70 VA: 0x58F1D70
	public void set_SceneMesh(OOLAACNCNLH value) { }

	// RVA: 0x58F1DE0 Offset: 0x58F1DE0 VA: 0x58F1DE0
	private void ClearOtherResDependence() { }

	// RVA: 0x58F1FF4 Offset: 0x58F1FF4 VA: 0x58F1FF4
	private void OnMeshChanged(UGCResource res) { }

	// RVA: 0x58F2150 Offset: 0x58F2150 VA: 0x58F2150 Slot: 11
	protected override void AfterOneDependLoaded() { }

	// RVA: 0x58F21CC Offset: 0x58F21CC VA: 0x58F21CC Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x58F27D0 Offset: 0x58F27D0 VA: 0x58F27D0
	private GameObject InstantiateFromCustom() { }

	// RVA: 0x58F331C Offset: 0x58F331C VA: 0x58F331C
	private void MakeSkinnedBones(SkinnedMeshRenderer skinnedMeshRenderer, Dictionary<string, Transform> boneMap) { }

	// RVA: 0x58F289C Offset: 0x58F289C VA: 0x58F289C
	public void BuildGameObject(GameObject obj, Dictionary<string, Transform> boneMap) { }

	// RVA: 0x58F38C0 Offset: 0x58F38C0 VA: 0x58F38C0
	public GameObject Instantiate() { }

	// RVA: 0x58F3BD4 Offset: 0x58F3BD4 VA: 0x58F3BD4 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x58F3E10 Offset: 0x58F3E10 VA: 0x58F3E10 Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x58F2068 Offset: 0x58F2068 VA: 0x58F2068
	private void UpdateInstantiateGameObject() { }

	// RVA: 0x58F3EAC Offset: 0x58F3EAC VA: 0x58F3EAC
	public void .ctor() { }

	// RVA: 0x58F3EB4 Offset: 0x58F3EB4 VA: 0x58F3EB4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x58F3F20 Offset: 0x58F3F20 VA: 0x58F3F20
	private void <LoadFromData>b__15_0(bool succ, UGCGameObject resObj) { }

	[CompilerGenerated]
	// RVA: 0x58F3FFC Offset: 0x58F3FFC VA: 0x58F3FFC
	private void <LoadFromData>b__15_1(bool succ, UGCMesh resObj) { }

	// RVA: 0x58F40BC Offset: 0x58F40BC VA: 0x58F40BC
	public void <>iFixBaseProxy_AfterOneDependLoaded() { }

	// RVA: 0x58F40C4 Offset: 0x58F40C4 VA: 0x58F40C4
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x58F40CC Offset: 0x58F40CC VA: 0x58F40CC
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x58F40D4 Offset: 0x58F40D4 VA: 0x58F40D4
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 33279
{

	// Fields
	public int cacheIndex; // 0x10
	public UGCGameObject <>4__this; // 0x18

	// Methods

	// RVA: 0x58F27C0 Offset: 0x58F27C0 VA: 0x58F27C0
	public void .ctor() { }

	// RVA: 0x58F40DC Offset: 0x58F40DC VA: 0x58F40DC
	internal void <LoadFromData>b__2(bool succ, UGCMaterial resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_1 // TypeDefIndex: 33280
{

	// Fields
	public int cacheIndex; // 0x10
	public UGCGameObject <>4__this; // 0x18

	// Methods

	// RVA: 0x58F27C8 Offset: 0x58F27C8 VA: 0x58F27C8
	public void .ctor() { }

	// RVA: 0x58F417C Offset: 0x58F417C VA: 0x58F417C
	internal void <LoadFromData>b__3(bool succ, UGCMesh resObj) { }
}
