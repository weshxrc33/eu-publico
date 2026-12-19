// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class UMASkeleton // TypeDefIndex: 1166
{

	// Fields
	protected bool updating; // 0x10
	protected int frame; // 0x14
	[CompilerGenerated]
	private int <rootBoneHash>k__BackingField; // 0x18
	private List<UMASkeleton.BoneData> boneHashDataBackup; // 0x20
	private Dictionary<int, UMASkeleton.BoneData> boneHashDataLookup; // 0x28

	// Properties
	public int rootBoneHash { get; set; }
	public virtual int boneCount { get; }
	private Dictionary<int, UMASkeleton.BoneData> boneHashData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1ACCF50 Offset: 0x1ACCF50 VA: 0x1ACCF50
	public int get_rootBoneHash() { }

	[CompilerGenerated]
	// RVA: 0x1ACCF58 Offset: 0x1ACCF58 VA: 0x1ACCF58
	protected void set_rootBoneHash(int value) { }

	// RVA: 0x1ACCF60 Offset: 0x1ACCF60 VA: 0x1ACCF60 Slot: 4
	public virtual int get_boneCount() { }

	// RVA: 0x1ACCFBC Offset: 0x1ACCFBC VA: 0x1ACCFBC
	private Dictionary<int, UMASkeleton.BoneData> get_boneHashData() { }

	// RVA: 0x1ACD1F4 Offset: 0x1ACD1F4 VA: 0x1ACD1F4
	private void set_boneHashData(Dictionary<int, UMASkeleton.BoneData> value) { }

	// RVA: 0x1ACD2B8 Offset: 0x1ACD2B8 VA: 0x1ACD2B8
	public void .ctor(Transform rootBone) { }

	// RVA: 0x1ACD67C Offset: 0x1ACD67C VA: 0x1ACD67C
	protected void .ctor() { }

	// RVA: 0x1ACD708 Offset: 0x1ACD708 VA: 0x1ACD708 Slot: 5
	public virtual void BeginSkeletonUpdate() { }

	// RVA: 0x1ACD724 Offset: 0x1ACD724 VA: 0x1ACD724 Slot: 6
	public virtual void EndSkeletonUpdate() { }

	// RVA: 0x1ACD3F4 Offset: 0x1ACD3F4 VA: 0x1ACD3F4
	private void AddBonesRecursive(Transform transform) { }

	// RVA: 0x1ACD734 Offset: 0x1ACD734 VA: 0x1ACD734 Slot: 7
	public virtual bool HasBone(int nameHash) { }

	// RVA: 0x1ACD7A0 Offset: 0x1ACD7A0 VA: 0x1ACD7A0 Slot: 8
	public virtual void AddBone(UMATransform transform) { }

	// RVA: 0x1ACD9BC Offset: 0x1ACD9BC VA: 0x1ACD9BC Slot: 9
	public virtual Transform GetBoneTransform(int nameHash) { }

	// RVA: 0x1ACDA68 Offset: 0x1ACDA68 VA: 0x1ACDA68 Slot: 10
	public virtual GameObject GetBoneGameObject(int nameHash) { }

	// RVA: 0x1ACDB20 Offset: 0x1ACDB20 VA: 0x1ACDB20 Slot: 11
	public virtual void SetPosition(int nameHash, Vector3 position) { }

	// RVA: 0x1ACDBE8 Offset: 0x1ACDBE8 VA: 0x1ACDBE8 Slot: 12
	public virtual void SetScale(int nameHash, Vector3 scale) { }

	// RVA: 0x1ACDCB0 Offset: 0x1ACDCB0 VA: 0x1ACDCB0 Slot: 13
	public virtual void SetRotation(int nameHash, Quaternion rotation) { }

	// RVA: 0x1ACDD80 Offset: 0x1ACDD80 VA: 0x1ACDD80 Slot: 14
	public virtual void ResetAll() { }

	// RVA: 0x1ACE028 Offset: 0x1ACE028 VA: 0x1ACE028 Slot: 15
	public virtual void ResetScales() { }

	// RVA: 0x1ACE210 Offset: 0x1ACE210 VA: 0x1ACE210
	public static int StringToHash(string name) { }

	// RVA: 0x1ACE218 Offset: 0x1ACE218 VA: 0x1ACE218 Slot: 16
	public virtual Transform[] HashesToTransforms(int[] boneNameHashes) { }

	// RVA: 0x1ACE374 Offset: 0x1ACE374 VA: 0x1ACE374 Slot: 17
	public virtual Transform[] HashesToTransforms(List<int> boneNameHashes) { }

	// RVA: 0x1ACE504 Offset: 0x1ACE504 VA: 0x1ACE504 Slot: 18
	public virtual void EnsureBone(UMATransform umaTransform) { }

	// RVA: 0x1ACE674 Offset: 0x1ACE674 VA: 0x1ACE674 Slot: 19
	public virtual void EnsureBoneHierarchy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class BoneData // TypeDefIndex: 1165
{

	// Fields
	public Transform boneTransform; // 0x10
	public UMATransform umaTransform; // 0x18
	public int accessedFrame; // 0x20

	// Methods

	// RVA: 0x1ACD72C Offset: 0x1ACD72C VA: 0x1ACD72C
	public void .ctor() { }
}
