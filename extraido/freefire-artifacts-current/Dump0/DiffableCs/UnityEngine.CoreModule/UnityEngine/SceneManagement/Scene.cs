// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.SceneManagement
[NativeHeader("Runtime/Export/SceneManager/Scene.bindings.h")]
[Serializable]
public struct Scene // TypeDefIndex: 42540
{

	// Fields
	[SerializeField]
	[HideInInspector]
	private int m_Handle; // 0x0

	// Properties
	public int handle { get; }
	public string path { get; }
	public string name { get; }
	public bool isLoaded { get; }
	public int rootCount { get; }

	// Methods

	[StaticAccessor("SceneBindings")]
	// RVA: 0x8DB3FD0 Offset: 0x8DB3FD0 VA: 0x8DB3FD0
	private static bool IsValidInternal(int sceneHandle) { }

	[StaticAccessor("SceneBindings")]
	// RVA: 0x8DB4020 Offset: 0x8DB4020 VA: 0x8DB4020
	private static string GetPathInternal(int sceneHandle) { }

	[StaticAccessor("SceneBindings")]
	// RVA: 0x8DB4070 Offset: 0x8DB4070 VA: 0x8DB4070
	private static string GetNameInternal(int sceneHandle) { }

	[StaticAccessor("SceneBindings")]
	// RVA: 0x8DB40C0 Offset: 0x8DB40C0 VA: 0x8DB40C0
	private static bool GetIsLoadedInternal(int sceneHandle) { }

	[StaticAccessor("SceneBindings")]
	// RVA: 0x8DB4110 Offset: 0x8DB4110 VA: 0x8DB4110
	private static int GetRootCountInternal(int sceneHandle) { }

	[StaticAccessor("SceneBindings")]
	// RVA: 0x8DB4160 Offset: 0x8DB4160 VA: 0x8DB4160
	private static void GetRootGameObjectsInternal(int sceneHandle, object resultRootList) { }

	// RVA: 0x8DB41C4 Offset: 0x8DB41C4 VA: 0x8DB41C4
	public int get_handle() { }

	// RVA: 0x8DB41D4 Offset: 0x8DB41D4 VA: 0x8DB41D4
	public bool IsValid() { }

	// RVA: 0x8DB4274 Offset: 0x8DB4274 VA: 0x8DB4274
	public string get_path() { }

	// RVA: 0x8DB4314 Offset: 0x8DB4314 VA: 0x8DB4314
	public string get_name() { }

	// RVA: 0x8DB43B4 Offset: 0x8DB43B4 VA: 0x8DB43B4
	public bool get_isLoaded() { }

	// RVA: 0x8DB4454 Offset: 0x8DB4454 VA: 0x8DB4454
	public int get_rootCount() { }

	// RVA: 0x8DB44F4 Offset: 0x8DB44F4 VA: 0x8DB44F4
	public GameObject[] GetRootGameObjects() { }

	// RVA: 0x8DB45D4 Offset: 0x8DB45D4 VA: 0x8DB45D4
	public void GetRootGameObjects(List<GameObject> rootGameObjects) { }

	// RVA: 0x8DB48D0 Offset: 0x8DB48D0 VA: 0x8DB48D0
	public static bool op_Equality(Scene lhs, Scene rhs) { }

	// RVA: 0x8DB48DC Offset: 0x8DB48DC VA: 0x8DB48DC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DB48EC Offset: 0x8DB48EC VA: 0x8DB48EC Slot: 0
	public override bool Equals(object other) { }
}
