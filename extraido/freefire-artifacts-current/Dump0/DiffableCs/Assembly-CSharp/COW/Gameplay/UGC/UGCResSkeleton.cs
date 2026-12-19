// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResSkeleton : UGCResource // TypeDefIndex: 33390
{

	// Fields
	private GameObject m_unitySkeleton; // 0x50
	protected LGHHMCEDCGC m_resSkeletonData; // 0x58

	// Methods

	// RVA: 0x592629C Offset: 0x592629C VA: 0x592629C Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x59263B0 Offset: 0x59263B0 VA: 0x59263B0 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x5926494 Offset: 0x5926494 VA: 0x5926494
	public GameObject BuildGameObject(GameObject skeletonObj, Dictionary<string, Transform> outBoneNameMap, Dictionary<string, Transform> forceUseBone) { }

	// RVA: 0x5926B34 Offset: 0x5926B34 VA: 0x5926B34
	public void MergeSkeleton(GameObject skeletonObj, Dictionary<string, Transform> outBoneNameMap, Dictionary<string, Transform> forceUseBone) { }

	// RVA: 0x59267C8 Offset: 0x59267C8 VA: 0x59267C8
	private void MakeBoneGameObject(LDMAPAAFJBM boneData, Transform parent, Dictionary<string, Transform> outBoneNameMap, Dictionary<string, Transform> forceUseBone) { }

	// RVA: 0x5926E60 Offset: 0x5926E60 VA: 0x5926E60
	public void .ctor() { }

	// RVA: 0x5926E68 Offset: 0x5926E68 VA: 0x5926E68
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x5926E70 Offset: 0x5926E70 VA: 0x5926E70
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }
}
