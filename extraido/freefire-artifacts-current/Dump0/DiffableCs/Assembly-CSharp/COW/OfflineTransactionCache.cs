// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class OfflineTransactionCache // TypeDefIndex: 24568
{

	// Fields
	private const string KEY_V1 = "OfflineTransactions";
	private const string KEY_V2_FORMAT = "OfflineTransactions_{0}";
	private const string KEY_V3_FORMAT = "OfflineTransactionsV3_{0}";

	// Methods

	// RVA: 0x4453F84 Offset: 0x4453F84 VA: 0x4453F84
	private static string GetOpenID() { }

	// RVA: 0x4454018 Offset: 0x4454018 VA: 0x4454018
	private static string GetV2Key() { }

	// RVA: 0x445409C Offset: 0x445409C VA: 0x445409C
	private static string GetV3Key() { }

	// RVA: 0x4454120 Offset: 0x4454120 VA: 0x4454120
	private static bool ShouldLog() { }

	// RVA: 0x44541C0 Offset: 0x44541C0 VA: 0x44541C0
	private static string NormalizeProductId(string productIdentifier) { }

	// RVA: 0x4454274 Offset: 0x4454274 VA: 0x4454274
	private static long GetServerTimestamp() { }

	// RVA: 0x445430C Offset: 0x445430C VA: 0x445430C
	private static JSONNode ParseJson(string raw) { }

	// RVA: 0x4454470 Offset: 0x4454470 VA: 0x4454470
	private static JSONNode ReadV1() { }

	// RVA: 0x445451C Offset: 0x445451C VA: 0x445451C
	private static JSONNode ReadV2() { }

	// RVA: 0x44545C0 Offset: 0x44545C0 VA: 0x44545C0
	private static JSONNode ReadV3() { }

	// RVA: 0x4454664 Offset: 0x4454664 VA: 0x4454664
	private static bool HasValue(JSONNode json, string productId) { }

	// RVA: 0x4454740 Offset: 0x4454740 VA: 0x4454740
	private static void ClearFromKey(string key, string productId, string version) { }

	// RVA: 0x445490C Offset: 0x445490C VA: 0x445490C
	public static void Cache(string productIdentifier) { }

	// RVA: 0x4454B54 Offset: 0x4454B54 VA: 0x4454B54
	public static void Clear(string productIdentifier) { }

	// RVA: 0x4454C60 Offset: 0x4454C60 VA: 0x4454C60
	public static bool Contains(string productIdentifier) { }

	// RVA: 0x4454E50 Offset: 0x4454E50 VA: 0x4454E50
	public static List<string> FilterPending(IEnumerable<string> productIds) { }

	// RVA: 0x4455358 Offset: 0x4455358 VA: 0x4455358
	public static long GetCachedTimestamp(string productIdentifier) { }
}
