// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BodyPartUtilByName : MonoBehaviour // TypeDefIndex: 11200
{

	// Fields
	private bool m_updatePerFrame; // 0x20
	private bool m_updateThisFrame; // 0x21
	private bool m_isFindBoneTransformThisFrame; // 0x22
	private List<BodyPartUtilByName.BoneInfo> m_bones; // 0x28

	// Properties
	public bool UpdatePerFrame { get; set; }

	// Methods

	// RVA: 0x42DB558 Offset: 0x42DB558 VA: 0x42DB558
	public bool get_UpdatePerFrame() { }

	// RVA: 0x42DB5B0 Offset: 0x42DB5B0 VA: 0x42DB5B0
	public void set_UpdatePerFrame(bool value) { }

	// RVA: 0x42DB614 Offset: 0x42DB614 VA: 0x42DB614
	public void Clear(bool isClearAll = false) { }

	// RVA: 0x42DB6D4 Offset: 0x42DB6D4 VA: 0x42DB6D4
	public void SetBoneDynamicScale(string boneName, Transform bone, Vector3 scale) { }

	// RVA: 0x42DB97C Offset: 0x42DB97C VA: 0x42DB97C
	private bool TryGetBone(string boneName, out BodyPartUtilByName.BoneInfo boneInfo) { }

	// RVA: 0x42DBACC Offset: 0x42DBACC VA: 0x42DBACC
	public void ReFindBoneTransform() { }

	// RVA: 0x42DBB28 Offset: 0x42DBB28 VA: 0x42DBB28
	public void AddOrUpdateBoneScale(string boneName, float scale) { }

	// RVA: 0x42DBD00 Offset: 0x42DBD00 VA: 0x42DBD00
	private void LateUpdate() { }

	// RVA: 0x42DBF0C Offset: 0x42DBF0C VA: 0x42DBF0C
	private void setAllBoneScale() { }

	// RVA: 0x42DBDC0 Offset: 0x42DBDC0 VA: 0x42DBDC0
	private void searchAllBoneTransform() { }

	// RVA: 0x42DC058 Offset: 0x42DC058 VA: 0x42DC058
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BoneInfo // TypeDefIndex: 11199
{

	// Fields
	public int index; // 0x10
	public string boneName; // 0x18
	public Vector3 scale; // 0x20
	public Transform transform; // 0x30
	public bool enableScale; // 0x38
	public bool enablePosition; // 0x39
	public Vector3 worldPosition; // 0x3C
	public bool enableRotation; // 0x48

	// Methods

	// RVA: 0x42DBAC4 Offset: 0x42DBAC4 VA: 0x42DBAC4
	public void .ctor() { }
}
