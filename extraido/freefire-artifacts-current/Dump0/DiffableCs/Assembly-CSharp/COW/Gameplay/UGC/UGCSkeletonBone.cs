// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCSkeletonBone // TypeDefIndex: 32899
{

	// Fields
	private UGCSkeletonBoneOwner m_owner; // 0x10
	private bool m_isBoneMissed; // 0x18
	public string BoneName; // 0x20
	public Transform BoneTransform; // 0x28
	public int BoneDepth; // 0x30
	public bool SkipAutoRebind; // 0x34
	public Vector3 IKAxis; // 0x38
	public int localScaleFlag; // 0x44
	public UGCSkeletonBone.EBoneControlPriority localScalePriority; // 0x48
	public Vector3 localScale; // 0x4C
	public int worldPositionFlag; // 0x58
	public UGCSkeletonBone.EBoneControlPriority worldPositionPriority; // 0x5C
	public Vector3 worldPosition; // 0x60
	public int localOffsetFlag; // 0x6C
	public UGCSkeletonBone.EBoneControlPriority localOffsetPriority; // 0x70
	public Vector3 localPositionOffset; // 0x74
	public int worldRotationFlag; // 0x80
	public UGCSkeletonBone.EBoneControlPriority worldRotationPriority; // 0x84
	public Quaternion worldRatation; // 0x88
	private string ugcEntityID; // 0x98
	private string m_gsUGCEntityID; // 0xA0

	// Properties
	public UGCSkeletonBoneOwner Owner { get; }
	public string AttachedEntityID { get; }
	public string AttachedGSEntityID { get; }

	// Methods

	// RVA: 0x5797868 Offset: 0x5797868 VA: 0x5797868
	public UGCSkeletonBoneOwner get_Owner() { }

	// RVA: 0x57978C8 Offset: 0x57978C8 VA: 0x57978C8
	public void Create(UGCSkeletonBoneOwner owner, string boneName) { }

	// RVA: 0x579795C Offset: 0x579795C VA: 0x579795C
	public void RebindTransform() { }

	// RVA: 0x57979C4 Offset: 0x57979C4 VA: 0x57979C4
	public void ValidateBoneGameObject() { }

	// RVA: 0x5797D08 Offset: 0x5797D08 VA: 0x5797D08
	public void RemoveMountPointEntity() { }

	// RVA: 0x5797F68 Offset: 0x5797F68 VA: 0x5797F68
	public bool IsNeedLateUpdate() { }

	// RVA: 0x5798024 Offset: 0x5798024 VA: 0x5798024
	private void removeFlagAndPriority(UGCSkeletonBone.EBoneControlPriority priority, ref int flag, ref UGCSkeletonBone.EBoneControlPriority priorityRef) { }

	// RVA: 0x57984FC Offset: 0x57984FC VA: 0x57984FC
	private void addFlagAndPriority(UGCSkeletonBone.EBoneControlPriority priority, ref int flag, ref UGCSkeletonBone.EBoneControlPriority priorityRef) { }

	// RVA: 0x5798754 Offset: 0x5798754 VA: 0x5798754
	public void RemoveLocalScale(UGCSkeletonBone.EBoneControlPriority priority) { }

	// RVA: 0x579889C Offset: 0x579889C VA: 0x579889C
	public void RemoveWorldRotation(UGCSkeletonBone.EBoneControlPriority priority) { }

	// RVA: 0x5798910 Offset: 0x5798910 VA: 0x5798910
	public void AddLocalScale(UGCSkeletonBone.EBoneControlPriority priority) { }

	// RVA: 0x5798984 Offset: 0x5798984 VA: 0x5798984
	public void AddWorldRotation(UGCSkeletonBone.EBoneControlPriority priority) { }

	// RVA: 0x57989F8 Offset: 0x57989F8 VA: 0x57989F8
	public bool SetLocalScale(Vector3 scale, UGCSkeletonBone.EBoneControlPriority priority = 2) { }

	// RVA: 0x5798ABC Offset: 0x5798ABC VA: 0x5798ABC
	public bool SetWorldPosition(Vector3 pos, UGCSkeletonBone.EBoneControlPriority priority = 2) { }

	// RVA: 0x5798B80 Offset: 0x5798B80 VA: 0x5798B80
	public bool SetWorldRotation(Quaternion rot, UGCSkeletonBone.EBoneControlPriority priority = 2) { }

	// RVA: 0x5798C4C Offset: 0x5798C4C VA: 0x5798C4C
	public void ApplyTransformOnLateUpdate() { }

	// RVA: 0x5798DD8 Offset: 0x5798DD8 VA: 0x5798DD8
	public string get_AttachedEntityID() { }

	// RVA: 0x5798E38 Offset: 0x5798E38 VA: 0x5798E38
	public string get_AttachedGSEntityID() { }

	// RVA: 0x5798E98 Offset: 0x5798E98 VA: 0x5798E98
	public void AttachGSUGCEntity(string ugcEntityID) { }

	// RVA: 0x5799490 Offset: 0x5799490 VA: 0x5799490
	public void ReAttachUGCEntity(UGCRuntime runtime) { }

	// RVA: 0x5799670 Offset: 0x5799670 VA: 0x5799670
	public void AttachUGCEntity(UGCRuntime runtime, string ugcEntityID) { }

	// RVA: 0x5799A68 Offset: 0x5799A68 VA: 0x5799A68
	public void Destroy() { }

	// RVA: 0x5799DC8 Offset: 0x5799DC8 VA: 0x5799DC8
	public UGCLogicEntity GetEntity() { }

	// RVA: 0x5799178 Offset: 0x5799178 VA: 0x5799178
	private void fetchUGCEntityProperty() { }

	// RVA: 0x5799E54 Offset: 0x5799E54 VA: 0x5799E54
	public void OnRepChange(long propID, UGCSimpleValue value) { }

	// RVA: 0x579A090 Offset: 0x579A090 VA: 0x579A090
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBoneControlPriority // TypeDefIndex: 32898
{

	// Fields
	public int value__; // 0x0
	public const UGCSkeletonBone.EBoneControlPriority none = 0;
	public const UGCSkeletonBone.EBoneControlPriority buildin = 1;
	public const UGCSkeletonBone.EBoneControlPriority property = 2;
	public const UGCSkeletonBone.EBoneControlPriority controller = 3;
	public const UGCSkeletonBone.EBoneControlPriority staticMount = 4;
	public const UGCSkeletonBone.EBoneControlPriority max = 5;
}
