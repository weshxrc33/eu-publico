// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCResourceIndexManager // TypeDefIndex: 32845
{

	// Fields
	private const string RESOURCE_DATA = "ResourceIndex.bytes";
	private const string RESOURCE_JSON = "ResourceIndex.json";
	private static readonly Dictionary<string, UGCResourceIndexEntry> s_Index; // 0x0
	private static bool s_Loaded; // 0x8
	private static bool s_HasResourceIndex; // 0x9
	private static bool s_Dirty; // 0xA

	// Methods

	// RVA: 0x5766860 Offset: 0x5766860 VA: 0x5766860
	public static bool TryGet(string uuidWithVersion, out UGCResourceIndexEntry entry) { }

	// RVA: 0x5766DA0 Offset: 0x5766DA0 VA: 0x5766DA0
	public static bool Contains(string uuidWithVersion) { }

	// RVA: 0x5766EA8 Offset: 0x5766EA8 VA: 0x5766EA8
	public static void CopyEntries(List<KeyValuePair<string, UGCResourceIndexEntry>> outList) { }

	// RVA: 0x576718C Offset: 0x576718C VA: 0x576718C
	public static string BuildLocalBytesPath(UGCResourceIndexEntry entry) { }

	// RVA: 0x57636E0 Offset: 0x57636E0 VA: 0x57636E0
	public static void Upsert(UGCResourceShopMetaData metaData) { }

	// RVA: 0x576730C Offset: 0x576730C VA: 0x576730C
	public static bool TryMergeFromMetaData(UGCResourceShopMetaData metaData) { }

	// RVA: 0x576760C Offset: 0x576760C VA: 0x576760C
	public static void FlushIfDirty() { }

	// RVA: 0x57676D0 Offset: 0x57676D0 VA: 0x57676D0
	private static void FillMissingUrlsFromShopDictionary() { }

	// RVA: 0x5767E5C Offset: 0x5767E5C VA: 0x5767E5C
	public static void Remove(string uuidWithVersion) { }

	// RVA: 0x5767F58 Offset: 0x5767F58 VA: 0x5767F58
	public static bool TryReplaceAllOlderWith(UGCResourceShopMetaData newerMeta) { }

	// RVA: 0x57669A4 Offset: 0x57669A4 VA: 0x57669A4
	private static void EnsureLoaded() { }

	// RVA: 0x57679D8 Offset: 0x57679D8 VA: 0x57679D8
	private static void Save() { }

	// RVA: 0x5768368 Offset: 0x5768368 VA: 0x5768368
	private static string GetResourceDataPath() { }

	// RVA: 0x5768564 Offset: 0x5768564 VA: 0x5768564
	private static string GetResourceJsonPath() { }

	// RVA: 0x576842C Offset: 0x576842C VA: 0x576842C
	private static string BuildUUIDWithVersion(ulong resourceId, int version) { }

	// RVA: 0x5768630 Offset: 0x5768630 VA: 0x5768630
	private static void .cctor() { }
}
