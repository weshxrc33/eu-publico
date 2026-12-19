// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceCollider : UGCResource // TypeDefIndex: 33335
{

	// Fields
	private OKABLOCIBFL m_resColliderData; // 0x50
	private string[] m_dependencies; // 0x58
	private UGCMesh[] m_cacheColMesh; // 0x60
	private static string ImGameObjectName; // 0x0

	// Properties
	public OKABLOCIBFL ColliderData { get; set; }

	// Methods

	// RVA: 0x590CD58 Offset: 0x590CD58 VA: 0x590CD58
	public OKABLOCIBFL get_ColliderData() { }

	// RVA: 0x590CDB8 Offset: 0x590CDB8 VA: 0x590CDB8
	public void set_ColliderData(OKABLOCIBFL value) { }

	// RVA: 0x590CE28 Offset: 0x590CE28 VA: 0x590CE28
	private void ClearOtherResDependence() { }

	// RVA: 0x590CF54 Offset: 0x590CF54 VA: 0x590CF54 Slot: 11
	protected override void AfterOneDependLoaded() { }

	// RVA: 0x590D0A0 Offset: 0x590D0A0 VA: 0x590D0A0 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x590D490 Offset: 0x590D490 VA: 0x590D490
	public static void BuildGameObject(GameObject obj, List<GNFHPKNNADB> colList, UGCMesh[] cacheColMesh) { }

	// RVA: 0x590DD54 Offset: 0x590DD54 VA: 0x590DD54
	public void Instantiate(GameObject parentObj) { }

	// RVA: 0x590DE24 Offset: 0x590DE24 VA: 0x590DE24 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x590DE9C Offset: 0x590DE9C VA: 0x590DE9C Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x590CFC8 Offset: 0x590CFC8 VA: 0x590CFC8
	private void UpdateInstantiateGameObject() { }

	// RVA: 0x590DF38 Offset: 0x590DF38 VA: 0x590DF38
	public void .ctor() { }

	// RVA: 0x590DF48 Offset: 0x590DF48 VA: 0x590DF48
	private static void .cctor() { }

	// RVA: 0x590DFB4 Offset: 0x590DFB4 VA: 0x590DFB4
	public void <>iFixBaseProxy_AfterOneDependLoaded() { }

	// RVA: 0x590DFB8 Offset: 0x590DFB8 VA: 0x590DFB8
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x590E01C Offset: 0x590E01C VA: 0x590E01C
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x590E094 Offset: 0x590E094 VA: 0x590E094
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 33334
{

	// Fields
	public int cacheIndex; // 0x10
	public UGCResourceCollider <>4__this; // 0x18

	// Methods

	// RVA: 0x590D488 Offset: 0x590D488 VA: 0x590D488
	public void .ctor() { }

	// RVA: 0x590E0E8 Offset: 0x590E0E8 VA: 0x590E0E8
	internal void <LoadFromData>b__0(bool succ, UGCMesh resObj) { }
}
