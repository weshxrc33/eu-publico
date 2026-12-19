// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class LandingPOIHistoryHelper // TypeDefIndex: 13681
{

	// Fields
	private const string HistoryKeyFormat = "LandingPOI_History_{0}_{1}_{2}";
	private const string LastMatchKeyFormat = "LandingPOI_LastMatch_{0}_{1}_{2}";
	private static Dictionary<string, List<LandingPOIHistoryHelper.LandingPOIEntry>> m_HistoryCache; // 0x0
	private static Dictionary<string, string> m_LastMatchCache; // 0x8
	private static List<EALAGKDDLND> m_AirPlaceNameConfigCache; // 0x10
	private static Dictionary<uint, List<IACLGAEILIF>> m_PlaceNameDataCache; // 0x18

	// Properties
	public static int HistoryCountLimit { get; }

	// Methods

	// RVA: 0x65DFF44 Offset: 0x65DFF44 VA: 0x65DFF44
	public static int get_HistoryCountLimit() { }

	// RVA: 0x65EA128 Offset: 0x65EA128 VA: 0x65EA128
	private static string GetHistoryKey(ulong accountId, uint gameMode, uint mapId) { }

	// RVA: 0x65EA250 Offset: 0x65EA250 VA: 0x65EA250
	private static string GetLastMatchKey(ulong accountId, uint gameMode, uint mapId) { }

	// RVA: 0x65DFA74 Offset: 0x65DFA74 VA: 0x65DFA74
	public static List<LandingPOIHistoryHelper.LandingPOIEntry> GetHistory(ulong accountId, uint gameMode, uint mapId) { }

	// RVA: 0x65E0384 Offset: 0x65E0384 VA: 0x65E0384
	public static string GetLastMatchPOI(ulong accountId, uint gameMode, uint mapId) { }

	// RVA: 0x65E1534 Offset: 0x65E1534 VA: 0x65E1534
	public static void RecordLanding(ulong accountId, uint gameMode, uint mapId, string poiId) { }

	// RVA: 0x65EA380 Offset: 0x65EA380 VA: 0x65EA380
	private static void SaveHistoryToLocal(string key, List<LandingPOIHistoryHelper.LandingPOIEntry> list) { }

	// RVA: 0x65E0030 Offset: 0x65E0030 VA: 0x65E0030
	public static string GetFrequentPOI(List<LandingPOIHistoryHelper.LandingPOIEntry> history, float thresholdPercent) { }

	// RVA: 0x65E0BC4 Offset: 0x65E0BC4 VA: 0x65E0BC4
	public static Vector3 GetPOIWorldPosition(string poiId) { }

	// RVA: 0x65EA51C Offset: 0x65EA51C VA: 0x65EA51C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LandingPOIEntry // TypeDefIndex: 13679
{

	// Fields
	public string poiId; // 0x10

	// Methods

	// RVA: 0x65EA378 Offset: 0x65EA378 VA: 0x65EA378
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13680
{

	// Fields
	public static readonly LandingPOIHistoryHelper.<>c <>9; // 0x0
	public static Predicate<EALAGKDDLND> <>9__16_0; // 0x8

	// Methods

	// RVA: 0x65EA674 Offset: 0x65EA674 VA: 0x65EA674
	private static void .cctor() { }

	// RVA: 0x65EA6D8 Offset: 0x65EA6D8 VA: 0x65EA6D8
	public void .ctor() { }

	// RVA: 0x65EA6E0 Offset: 0x65EA6E0 VA: 0x65EA6E0
	internal bool <GetPOIWorldPosition>b__16_0(EALAGKDDLND e) { }
}
