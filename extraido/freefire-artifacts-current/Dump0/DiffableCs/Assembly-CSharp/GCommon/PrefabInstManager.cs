// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class PrefabInstManager // TypeDefIndex: 39240
{

	// Fields
	private static Dictionary<ResourceID, PrefabInstManager.SingletonResource> m_SingletonResPool; // 0x0
	private static HashSet<ResourceID> m_PrefabDirectlyRes; // 0x8
	private static GameObject m_Parent; // 0x10

	// Properties
	public static HashSet<ResourceID> PrefabDirectlyRes { get; }

	// Methods

	// RVA: 0x729BFEC Offset: 0x729BFEC VA: 0x729BFEC
	public static HashSet<ResourceID> get_PrefabDirectlyRes() { }

	// RVA: 0x729C0D8 Offset: 0x729C0D8 VA: 0x729C0D8
	public static bool IsUsingPrefabDirectly(ResourceID resId) { }

	// RVA: 0x729C0E0 Offset: 0x729C0E0 VA: 0x729C0E0
	public static GameObject BorrowPrefab(ResourceID resId, Object resObj, Transform parentTrans) { }

	// RVA: 0x729C154 Offset: 0x729C154 VA: 0x729C154
	public static void ReturnPrefab(ResourceID resId, Object resObj) { }

	// RVA: 0x729C1E8 Offset: 0x729C1E8 VA: 0x729C1E8
	public static void ClearAllResource() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SingletonResource // TypeDefIndex: 39239
{

	// Fields
	public Object ResObj; // 0x10
	public GameObject Obj; // 0x18
	public bool IsFree; // 0x20

	// Methods

	// RVA: 0x729C1EC Offset: 0x729C1EC VA: 0x729C1EC
	public void .ctor(Object res, GameObject o) { }
}
