// Dll : Assembly-CSharp.dll
// Namespace: COW.FaceMask
[CreateAssetMenu(fileName = "FaceAnchorConfig_", menuName = "FFTools/FaceMask/Face Anchor Config", order = 0)]
public class FaceAnchorConfig : ScriptableObject // TypeDefIndex: 33716
{

	// Fields
	[Header("Identity")]
	public string characterId; // 0x18
	public FaceGender gender; // 0x20
	[Tooltip("角色根骨骼下作为脸部参考的骨骼名. 默认 bone_Head")]
	[Header("Bone Setting")]
	public string headBoneName; // 0x28
	[Header("Anchors (local position relative to head bone, in meters)")]
	public FaceAnchorConfig.AnchorEntry[] anchors; // 0x30
	[TextArea(2, 5)]
	[Header("Source Metadata (for debugging)")]
	public string sourceJsonPath; // 0x38
	public string sourceUnit; // 0x40
	public string sourceCoordinateSystem; // 0x48
	public string exportTime; // 0x50
	[Tooltip("FBX 导入缩放因子, 已经预乘进所有 anchor 的 localPosition 中. 仅作元数据展示.")]
	public float fbxImportScale; // 0x58
	private Dictionary<string, Vector3> _cache; // 0x60

	// Properties
	public int Count { get; }

	// Methods

	// RVA: 0x5A37B60 Offset: 0x5A37B60 VA: 0x5A37B60
	private void EnsureCache() { }

	// RVA: 0x5A37D80 Offset: 0x5A37D80 VA: 0x5A37D80
	public bool TryGetAnchor(string anchorName, out Vector3 localPos) { }

	// RVA: 0x5A37E3C Offset: 0x5A37E3C VA: 0x5A37E3C
	public Vector3 GetAnchorOrDefault(string anchorName, Vector3 fallback) { }

	// RVA: 0x5A37F28 Offset: 0x5A37F28 VA: 0x5A37F28
	public int get_Count() { }

	// RVA: 0x5A37FA0 Offset: 0x5A37FA0 VA: 0x5A37FA0
	public void RebuildCache() { }

	// RVA: 0x5A38010 Offset: 0x5A38010 VA: 0x5A38010
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public struct AnchorEntry // TypeDefIndex: 33715
{

	// Fields
	public string anchorName; // 0x0
	public Vector3 localPosition; // 0x8
}
