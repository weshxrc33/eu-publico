// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCSkeletonBoneOwner // TypeDefIndex: 32904
{

	// Fields
	public UGCSkeletonControlImpl MonoImpl; // 0x10
	public List<UGCSkeletonPartController> ControllerList; // 0x18
	public List<UGCSkeletonBone> BoneList; // 0x20
	public List<UGCSkeletonBone> BoneUpdateList; // 0x28
	private readonly Dictionary<string, GameObject> m_staticMountPoints; // 0x30
	private bool m_attachedEntitiesPooled; // 0x38
	private readonly Dictionary<Transform, bool> m_pooledChildActiveSelf; // 0x40
	private bool m_isRebindBoneTransform; // 0x48
	public EntityIndex OwnerEntityIndex; // 0x50
	public string OwnerEntityID; // 0x60
	public UGCEntityDataStore DataStore; // 0x68

	// Methods

	// RVA: 0x579A100 Offset: 0x579A100 VA: 0x579A100
	public Transform GetStaticMountPointTransform(string name) { }

	// RVA: 0x579A240 Offset: 0x579A240 VA: 0x579A240
	public void PreserveStaticMountPoints() { }

	// RVA: 0x579A420 Offset: 0x579A420 VA: 0x579A420
	private void ReturnStaticMountPointToPool(string name) { }

	// RVA: 0x579A6F4 Offset: 0x579A6F4 VA: 0x579A6F4
	public void PreserveBoneAttachedEntities() { }

	// RVA: 0x579A948 Offset: 0x579A948 VA: 0x579A948
	public void RemoveBoneAttachedEntities() { }

	// RVA: 0x579A754 Offset: 0x579A754 VA: 0x579A754
	private void ReturnBoneAttachedEntitiesToPool() { }

	// RVA: 0x579AB90 Offset: 0x579AB90 VA: 0x579AB90
	private void TakeReattachedEntitiesFromPool() { }

	// RVA: 0x579AD8C Offset: 0x579AD8C VA: 0x579AD8C
	private HashSet<Transform> BuildBoneAttachedSkipSet() { }

	// RVA: 0x579A9B8 Offset: 0x579A9B8 VA: 0x579A9B8
	private void ForEachBoneAttachedChild(UGCTransformModule transModule, bool includeStaticMountPoints, Action<Transform> action) { }

	// RVA: 0x579AFA4 Offset: 0x579AFA4 VA: 0x579AFA4
	private static void ForEachNodeChild(UGCTransformModule transModule, string entityID, Action<Transform> action) { }

	[IDTag(0)]
	// RVA: 0x579B1DC Offset: 0x579B1DC VA: 0x579B1DC
	private static bool IsFinite(float value) { }

	[IDTag(1)]
	// RVA: 0x579B25C Offset: 0x579B25C VA: 0x579B25C
	private static bool IsFinite(Vector3 value) { }

	// RVA: 0x579B448 Offset: 0x579B448 VA: 0x579B448
	public void ClearStaticMountPoints() { }

	// RVA: 0x579B58C Offset: 0x579B58C VA: 0x579B58C
	private void RemoveStaticMountPoint(string name) { }

	// RVA: 0x579B908 Offset: 0x579B908 VA: 0x579B908
	public void RefreshStaticMountPoints(IList<BDFHCNAFAFC> definitions, Dictionary<string, Transform> bones) { }

	// RVA: 0x579C894 Offset: 0x579C894 VA: 0x579C894
	private void RegisterStaticMountPointEntities() { }

	// RVA: 0x57982A4 Offset: 0x57982A4 VA: 0x57982A4
	public void RemoveFromUpdateList(UGCSkeletonBone bone) { }

	// RVA: 0x579835C Offset: 0x579835C VA: 0x579835C
	public void AddToUpdateList(UGCSkeletonBone bone) { }

	// RVA: 0x5797474 Offset: 0x5797474 VA: 0x5797474
	public void LateUpdate() { }

	// RVA: 0x579CF78 Offset: 0x579CF78 VA: 0x579CF78
	public void InitWithGameObject(GameObject go) { }

	// RVA: 0x579D260 Offset: 0x579D260 VA: 0x579D260
	public static UGCSkeletonBoneOwner GetFromGameObject(GameObject go) { }

	// RVA: 0x579D340 Offset: 0x579D340 VA: 0x579D340
	public static void UpdateSkeletonControlExtTransform(GameObject obj, Transform trans) { }

	// RVA: 0x579D4EC Offset: 0x579D4EC VA: 0x579D4EC
	public static UGCSkeletonBoneOwner GetOrCreateFromGameObject(GameObject go) { }

	// RVA: 0x579C5DC Offset: 0x579C5DC VA: 0x579C5DC
	public UGCSkeletonBone GetOrAddBone(string boneName) { }

	// RVA: 0x579D868 Offset: 0x579D868 VA: 0x579D868
	public void AddBoneController(UGCSkeletonPartController controller) { }

	// RVA: 0x579A5F0 Offset: 0x579A5F0 VA: 0x579A5F0
	public UGCSkeletonBone GetSkeletonBone(string boneName) { }

	// RVA: 0x579DAF4 Offset: 0x579DAF4 VA: 0x579DAF4
	public void ClearAllPriorityBoneLocalScale(UGCSkeletonBone.EBoneControlPriority priority) { }

	// RVA: 0x579DBD4 Offset: 0x579DBD4 VA: 0x579DBD4
	public void EasySetBoneLocalScale(string boneName, Vector3 scale, UGCSkeletonBone.EBoneControlPriority priority = 2) { }

	// RVA: 0x579B808 Offset: 0x579B808 VA: 0x579B808
	public void RebindBoneTransform(Transform extTransform) { }

	// RVA: 0x579CC8C Offset: 0x579CC8C VA: 0x579CC8C
	protected void rebindAllBoneTransform() { }

	// RVA: 0x579D99C Offset: 0x579D99C VA: 0x579D99C
	private void sortControllerList() { }

	// RVA: 0x579DE90 Offset: 0x579DE90 VA: 0x579DE90
	public static UGCSkeletonBoneOwner TryFindFromUGCEntity(UGCRuntime ugcRuntime, string entityID) { }

	// RVA: 0x579E0C4 Offset: 0x579E0C4 VA: 0x579E0C4
	public void AttachUGCEntity(UGCRuntime ugcRuntime, string entityID) { }

	// RVA: 0x5797694 Offset: 0x5797694 VA: 0x5797694
	public void OnDestroy() { }

	// RVA: 0x579D6E0 Offset: 0x579D6E0 VA: 0x579D6E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32900
{

	// Fields
	public static readonly UGCSkeletonBoneOwner.<>c <>9; // 0x0
	public static Comparison<UGCSkeletonPartController> <>9__38_0; // 0x8

	// Methods

	// RVA: 0x579E2C8 Offset: 0x579E2C8 VA: 0x579E2C8
	private static void .cctor() { }

	// RVA: 0x579E32C Offset: 0x579E32C VA: 0x579E32C
	public void .ctor() { }

	// RVA: 0x579E334 Offset: 0x579E334 VA: 0x579E334
	internal int <sortControllerList>b__38_0(UGCSkeletonPartController a, UGCSkeletonPartController b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 32901
{

	// Fields
	public UGCSkeletonBoneOwner <>4__this; // 0x10
	public Transform anchor; // 0x18

	// Methods

	// RVA: 0x579A9B0 Offset: 0x579A9B0 VA: 0x579A9B0
	public void .ctor() { }

	// RVA: 0x579E3AC Offset: 0x579E3AC VA: 0x579E3AC
	internal void <ReturnBoneAttachedEntitiesToPool>b__0(Transform trans) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 32902
{

	// Fields
	public Transform anchor; // 0x10
	public UGCSkeletonBoneOwner <>4__this; // 0x18

	// Methods

	// RVA: 0x579AD84 Offset: 0x579AD84 VA: 0x579AD84
	public void .ctor() { }

	// RVA: 0x579E4A8 Offset: 0x579E4A8 VA: 0x579E4A8
	internal void <TakeReattachedEntitiesFromPool>b__0(Transform trans) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 32903
{

	// Fields
	public HashSet<Transform> set; // 0x10

	// Methods

	// RVA: 0x579AF9C Offset: 0x579AF9C VA: 0x579AF9C
	public void .ctor() { }

	// RVA: 0x579E5F0 Offset: 0x579E5F0 VA: 0x579E5F0
	internal void <BuildBoneAttachedSkipSet>b__0(Transform trans) { }
}
