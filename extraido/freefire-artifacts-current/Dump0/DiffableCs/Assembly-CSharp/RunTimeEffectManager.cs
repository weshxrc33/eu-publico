// Dll : Assembly-CSharp.dll
// Namespace: 
public class RunTimeEffectManager : MonoBehaviour // TypeDefIndex: 457
{

	// Fields
	public RunTimeEffectManager.EffectElement[] m_EffectElements; // 0x20

	// Methods

	// RVA: 0x353F310 Offset: 0x353F310 VA: 0x353F310
	private void Awake() { }

	// RVA: 0x353F578 Offset: 0x353F578 VA: 0x353F578
	private static bool ScaleInLocalSpace(GameObject o) { }

	// RVA: 0x353F6CC Offset: 0x353F6CC VA: 0x353F6CC
	public void InitEffectElements() { }

	// RVA: 0x353FA08 Offset: 0x353FA08 VA: 0x353FA08
	private Transform FindTransformByName(Transform root, string name) { }

	// RVA: 0x353FA94 Offset: 0x353FA94 VA: 0x353FA94
	public static void ProcessBoneNameRefs(GameObject go, GameObject parentGo) { }

	// RVA: 0x353FDD0 Offset: 0x353FDD0 VA: 0x353FDD0
	public static bool ProcessBoneNameRefsWithAvatar(GameObject vfxGo, GameObject parentGO, IUmaAvatar avatar, bool processForBackPack = false, bool includeInactive = false) { }

	// RVA: 0x353FFA8 Offset: 0x353FFA8 VA: 0x353FFA8
	private static bool ProcessBoneNameRefsInAvatarPrefab(GameObject vfxGo, GameObject prefab, IUmaAvatar avatar, bool includeInactive) { }

	// RVA: 0x35406A0 Offset: 0x35406A0 VA: 0x35406A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EffectElement // TypeDefIndex: 456
{

	// Fields
	public Transform m_EffectTransForm; // 0x10
	public string m_TargetRootName; // 0x18
	public string m_TargetBoneName; // 0x20
	public bool ScaleWithParent; // 0x28
	public Transform TargetTransform; // 0x30

	// Methods

	// RVA: 0x3540710 Offset: 0x3540710 VA: 0x3540710
	public void .ctor() { }
}
