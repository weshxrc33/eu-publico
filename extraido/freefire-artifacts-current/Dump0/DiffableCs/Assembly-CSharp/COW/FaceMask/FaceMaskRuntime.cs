// Dll : Assembly-CSharp.dll
// Namespace: COW.FaceMask
public static class FaceMaskRuntime // TypeDefIndex: 33721
{

	// Fields
	public static readonly HashSet<string> FaceAnchorWhitelist; // 0x0
	public const string HeadBoneName = "bone_Head";

	// Methods

	// RVA: 0x5A397DC Offset: 0x5A397DC VA: 0x5A397DC
	public static Mesh BakeFaceMaskInPlace(Transform headBone, SkinnedMeshRenderer smr, FaceAnchorConfig config, FaceMaskRuntime.ApplyOptions options) { }

	// RVA: 0x5A3A9B0 Offset: 0x5A3A9B0 VA: 0x5A3A9B0
	private static Dictionary<string, Transform> CreateVirtualAnchors(Transform headBone, FaceAnchorConfig config) { }

	// RVA: 0x5A3B360 Offset: 0x5A3B360 VA: 0x5A3B360
	private static void DestroyAnchorMap(Dictionary<string, Transform> map, Transform headBone) { }

	// RVA: 0x5A3B5E4 Offset: 0x5A3B5E4 VA: 0x5A3B5E4
	private static Transform FindDirectChild(Transform parent, string childName) { }

	// RVA: 0x5A3B734 Offset: 0x5A3B734 VA: 0x5A3B734
	private static bool IsPureEmptyAnchor(Transform t) { }

	// RVA: 0x5A3AD04 Offset: 0x5A3AD04 VA: 0x5A3AD04
	private static int SnapMaskBones(SkinnedMeshRenderer smr, Dictionary<string, Transform> anchorMap, List<string> unsnapped, string characterId) { }

	// RVA: 0x5A3B858 Offset: 0x5A3B858 VA: 0x5A3B858
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ApplyOptions // TypeDefIndex: 33720
{

	// Fields
	public bool forceAnimatorTick; // 0x10
	public bool disableSmrAfterBake; // 0x11
	public bool destroyVirtualAnchors; // 0x12
	public bool recalculateTangents; // 0x13
	public int outputLayer; // 0x14
	public string outputNamePrefix; // 0x18

	// Methods

	// RVA: 0x5A39760 Offset: 0x5A39760 VA: 0x5A39760
	public void .ctor() { }
}
