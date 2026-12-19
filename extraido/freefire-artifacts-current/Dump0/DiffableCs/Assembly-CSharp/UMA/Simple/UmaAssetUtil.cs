// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public static class UmaAssetUtil // TypeDefIndex: 1191
{

	// Fields
	public const bool LoadNoCache = true;
	public const ResourceManager.ERefOwner RefOwner = 8;
	public const ResourceManager.ERefOwner RefOwnerNone = 0;
	public static bool LoadFromIndexer; // 0x0
	public static bool LoadFromResManager; // 0x1
	public static bool LoadFromAssetDatabase; // 0x2
	private static ResourceManager ResManagerInstance; // 0x8
	public static readonly uint INVALID_REQUEST_ID; // 0x10
	public static readonly uint INSTANT_REQUEST_ID; // 0x14
	public static readonly uint VALID_REQUEST_ID_START; // 0x18

	// Properties
	public static int AbRefCountGeneration { get; }

	// Methods

	// RVA: 0x1BD32BC Offset: 0x1BD32BC VA: 0x1BD32BC
	public static void Init() { }

	// RVA: 0x1BC8144 Offset: 0x1BC8144 VA: 0x1BC8144
	public static void LogDebug(string s) { }

	// RVA: 0x1BC82C8 Offset: 0x1BC82C8 VA: 0x1BC82C8
	public static void LogError(string s) { }

	// RVA: -1 Offset: -1
	public static T GetAsset<T>(string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EC3B4 Offset: 0x79EC3B4 VA: 0x79EC3B4
	|-UmaAssetUtil.GetAsset<object>
	*/

	// RVA: -1 Offset: -1
	public static T GetAsset<T>(string ab, string path, bool preload) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EC504 Offset: 0x79EC504 VA: 0x79EC504
	|-UmaAssetUtil.GetAsset<object>
	*/

	// RVA: 0x1BC7468 Offset: 0x1BC7468 VA: 0x1BC7468
	public static bool IsDelayedRequestId(uint id) { }

	// RVA: -1 Offset: -1
	public static uint GetAsset<T>(string ab, string path, Action<uint, bool, Object> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EC824 Offset: 0x79EC824 VA: 0x79EC824
	|-UmaAssetUtil.GetAsset<object>
	*/

	// RVA: 0x1BC7DE0 Offset: 0x1BC7DE0 VA: 0x1BC7DE0
	public static void CancelAsyncLoad(uint ticket) { }

	// RVA: 0x1BD3374 Offset: 0x1BD3374 VA: 0x1BD3374
	public static int get_AbRefCountGeneration() { }

	// RVA: 0x1BD3420 Offset: 0x1BD3420 VA: 0x1BD3420
	public static void UpdateAbRefCount(ICollection<SlotData> umaRecipeSlots, short delta) { }

	// RVA: 0x1BD3968 Offset: 0x1BD3968 VA: 0x1BD3968
	private static void UpdateAbRefCount(INameProvider asset, bool isSlot, short delta) { }

	// RVA: 0x1BD3AD8 Offset: 0x1BD3AD8 VA: 0x1BD3AD8
	private static void .cctor() { }
}
