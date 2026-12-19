// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCMesh : UGCResource // TypeDefIndex: 33289
{

	// Fields
	private bool m_isCustomMesh; // 0x50
	private Mesh m_unityMesh; // 0x58
	private List<Mesh> m_lodMeshes; // 0x60
	private int m_lodMeshLogicSizeType; // 0x68
	private int m_colliderLodMeshIndex; // 0x6C
	private string[] m_skinnedMeshBones; // 0x70
	private static float[][] ms_lodConfigs; // 0x0

	// Properties
	public int LodMeshCount { get; }
	public bool IsSkinnedMesh { get; }

	// Methods

	// RVA: 0x58F6C00 Offset: 0x58F6C00 VA: 0x58F6C00
	public int get_LodMeshCount() { }

	// RVA: 0x58ED374 Offset: 0x58ED374 VA: 0x58ED374
	public Mesh GetMesh() { }

	// RVA: 0x58F6C98 Offset: 0x58F6C98 VA: 0x58F6C98
	public Mesh GetColliderMesh() { }

	// RVA: 0x58F36DC Offset: 0x58F36DC VA: 0x58F36DC
	public string[] GetBones() { }

	// RVA: 0x58F3664 Offset: 0x58F3664 VA: 0x58F3664
	public bool get_IsSkinnedMesh() { }

	// RVA: 0x58F6D50 Offset: 0x58F6D50 VA: 0x58F6D50 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x58F6DF0 Offset: 0x58F6DF0 VA: 0x58F6DF0
	private void loadMeshFromData(byte[] data) { }

	// RVA: 0x58F6EC0 Offset: 0x58F6EC0 VA: 0x58F6EC0
	private void loadLODMeshFromData(byte[] data, int index) { }

	// RVA: 0x58F7334 Offset: 0x58F7334 VA: 0x58F7334
	private void loadNormalMeshFromData(byte[] data) { }

	// RVA: 0x58F74D0 Offset: 0x58F74D0 VA: 0x58F74D0 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x58F75B8 Offset: 0x58F75B8 VA: 0x58F75B8 Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x58F762C Offset: 0x58F762C VA: 0x58F762C
	private float[] ParseConfigs(uint lodMeshLogicSizeType) { }

	// RVA: 0x58F7AE8 Offset: 0x58F7AE8 VA: 0x58F7AE8
	public void UpdateOrBuildLodGroupIfNeed(MeshRenderer originMeshRenderer) { }

	// RVA: 0x58F822C Offset: 0x58F822C VA: 0x58F822C
	public void .ctor() { }

	// RVA: 0x58F8234 Offset: 0x58F8234 VA: 0x58F8234
	private static void .cctor() { }

	// RVA: 0x58F8410 Offset: 0x58F8410 VA: 0x58F8410
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x58F8418 Offset: 0x58F8418 VA: 0x58F8418
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x58F8420 Offset: 0x58F8420 VA: 0x58F8420
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ENLODMeshVersion // TypeDefIndex: 33288
{

	// Fields
	public int value__; // 0x0
	public const UGCMesh.ENLODMeshVersion first = 0;
	public const UGCMesh.ENLODMeshVersion withColliderLodIndex = 1;
}
