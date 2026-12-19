// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCTutorialGuideTargetRegistry // TypeDefIndex: 33188
{

	// Fields
	private static Dictionary<string, UIWidget> s_Widgets; // 0x0
	private static Dictionary<string, Vector3> s_Positions; // 0x8
	private static Dictionary<string, GameObject> s_GameObjects; // 0x10

	// Methods

	// RVA: 0x58B5B64 Offset: 0x58B5B64 VA: 0x58B5B64
	public static void Register(string key, UIWidget widget) { }

	// RVA: 0x58B5CF8 Offset: 0x58B5CF8 VA: 0x58B5CF8
	public static void Unregister(string key) { }

	// RVA: 0x58B5DC4 Offset: 0x58B5DC4 VA: 0x58B5DC4
	public static UIWidget GetWidget(string key) { }

	// RVA: 0x58B5F5C Offset: 0x58B5F5C VA: 0x58B5F5C
	public static void RegisterPosition(string key, Vector3 position) { }

	// RVA: 0x58B60DC Offset: 0x58B60DC VA: 0x58B60DC
	public static void UnregisterPosition(string key) { }

	// RVA: 0x58B61A8 Offset: 0x58B61A8 VA: 0x58B61A8
	public static bool TryGetPosition(string key, out Vector3 position) { }

	// RVA: 0x58B62D4 Offset: 0x58B62D4 VA: 0x58B62D4
	public static void RegisterGameObject(string key, GameObject go) { }

	// RVA: 0x58B6468 Offset: 0x58B6468 VA: 0x58B6468
	public static void UnregisterGameObject(string key) { }

	// RVA: 0x58B6534 Offset: 0x58B6534 VA: 0x58B6534
	public static GameObject GetGameObject(string key) { }

	// RVA: 0x58B66A4 Offset: 0x58B66A4 VA: 0x58B66A4
	public static void Clear() { }
}
