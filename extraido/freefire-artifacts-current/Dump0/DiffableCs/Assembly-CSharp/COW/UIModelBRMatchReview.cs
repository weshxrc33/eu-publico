// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBRMatchReview : UIBaseModel // TypeDefIndex: 25458
{

	// Fields
	private const int DEFAULT_MAX_STORED = 10;
	private const string FIRST_GUIDE_KEY = "BRMatchReview_FirstGuide_";
	private const string GUIDE_BUBBLE_DAILY_COUNT_KEY = "BRMatchReview_GuideBubbleDailyCount_";
	private const string CACHE_VERSION_KEY = "BRMatchReview_CacheVersion";
	private const string ASSIST_REVIEW_INFO_FILE_SUFFIX = ".json";
	private const float DEFAULT_AUTO_SCALE_ACTIVE_WINDOW_SEC = 30;
	private const float DEFAULT_AUTO_SCALE_SAFE_MARGIN_METER = 100;
	private const float DEFAULT_AUTO_SCALE_DIFF_THRESHOLD_METER = 50;
	private const float DEFAULT_AUTO_SCALE_STOP_THRESHOLD_METER = 10;
	private const float DEFAULT_AUTO_SCALE_MANUAL_IDLE_SEC = 10;
	private const float DEFAULT_AUTO_SCALE_MAX_SCALE = 4;
	private const float DEFAULT_AUTO_SCALE_CENTER_LERP_ALPHA = 0.0328;
	private const float DEFAULT_AUTO_SCALE_SCALE_LERP_ALPHA = 0.0328;
	private const bool DEFAULT_PATH_IS_HIDDEN_AFTER_DEATH = true;
	public const uint PropID_DataLoaded = 1;
	public const uint PropID_DataLoadFailed = 2;
	private BRMatchReviewReceiver m_Receiver; // 0x20
	private LIPMBAIFHEG m_MatchData; // 0x28
	private ulong m_MatchID; // 0x30
	private EBRMatchReviewChannel m_Channel; // 0x38

	// Properties
	public EBRMatchReviewChannel Channel { get; set; }
	public BRMatchReviewReceiver Receiver { get; }
	private ulong CurrentAccountID { get; }
	public bool HasData { get; }
	public int SavedMatchCount { get; }

	// Methods

	// RVA: 0x46E0DE4 Offset: 0x46E0DE4 VA: 0x46E0DE4
	public EBRMatchReviewChannel get_Channel() { }

	// RVA: 0x46E0E3C Offset: 0x46E0E3C VA: 0x46E0E3C
	public void set_Channel(EBRMatchReviewChannel value) { }

	// RVA: 0x46E0E9C Offset: 0x46E0E9C VA: 0x46E0E9C
	public static ulong GetLocalUserID() { }

	// RVA: 0x46E0F40 Offset: 0x46E0F40 VA: 0x46E0F40 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x46E0FA0 Offset: 0x46E0FA0 VA: 0x46E0FA0 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x46E1560 Offset: 0x46E1560 VA: 0x46E1560 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x46E15E8 Offset: 0x46E15E8 VA: 0x46E15E8
	public BRMatchReviewReceiver get_Receiver() { }

	// RVA: 0x46E16A0 Offset: 0x46E16A0 VA: 0x46E16A0
	private ulong get_CurrentAccountID() { }

	// RVA: 0x46E174C Offset: 0x46E174C VA: 0x46E174C
	public bool get_HasData() { }

	// RVA: 0x46E17AC Offset: 0x46E17AC VA: 0x46E17AC
	public int get_SavedMatchCount() { }

	// RVA: 0x46E18DC Offset: 0x46E18DC VA: 0x46E18DC
	public BRMatchReviewClientData GetClientData() { }

	// RVA: 0x46E1D00 Offset: 0x46E1D00 VA: 0x46E1D00
	public static BRMatchReviewAutoScaleConfig CreateAutoScaleConfig() { }

	// RVA: 0x46E1E64 Offset: 0x46E1E64 VA: 0x46E1E64
	public static BRMatchReviewPathConfig CreatePathConfig() { }

	// RVA: 0x46E1F34 Offset: 0x46E1F34 VA: 0x46E1F34
	public bool LoadMatchByID(ulong matchId, EBRMatchReviewChannel channel = 1) { }

	// RVA: 0x46E25BC Offset: 0x46E25BC VA: 0x46E25BC
	public bool HasMatchID(ulong matchId) { }

	// RVA: 0x46E2634 Offset: 0x46E2634 VA: 0x46E2634
	public bool HasMatchData(ulong matchId) { }

	// RVA: 0x46E26D8 Offset: 0x46E26D8 VA: 0x46E26D8
	public List<ulong> GetSavedMatchIDs() { }

	// RVA: 0x46E2928 Offset: 0x46E2928 VA: 0x46E2928
	public void MarkAssistReviewRead(ulong matchId, bool needRefreshAssistView = true) { }

	// RVA: 0x46E2FD4 Offset: 0x46E2FD4 VA: 0x46E2FD4
	public List<UIModelBRMatchReview.TodayReviewAssistInfo> GetTodayAssistReviewInfos() { }

	// RVA: 0x46E1810 Offset: 0x46E1810 VA: 0x46E1810
	public string[] GetDiskMatchFiles() { }

	// RVA: 0x46E33A4 Offset: 0x46E33A4 VA: 0x46E33A4
	public bool IsMatchReviewUnlocked() { }

	// RVA: 0x46E3498 Offset: 0x46E3498 VA: 0x46E3498
	public bool HasShownFirstGuide() { }

	// RVA: 0x46E368C Offset: 0x46E368C VA: 0x46E368C
	public void MarkFirstGuideShown() { }

	// RVA: 0x46E379C Offset: 0x46E379C VA: 0x46E379C
	public bool CanShowGuideBubbleToday(float maxTimePerDay) { }

	// RVA: 0x46E3AAC Offset: 0x46E3AAC VA: 0x46E3AAC
	public void MarkGuideBubbleShownToday() { }

	// RVA: 0x46E389C Offset: 0x46E389C VA: 0x46E389C
	private int GetTodayGuideBubbleShownCount() { }

	// RVA: 0x46E359C Offset: 0x46E359C VA: 0x46E359C
	private string GetFirstGuideKey(ulong accountId) { }

	// RVA: 0x46E3C74 Offset: 0x46E3C74 VA: 0x46E3C74
	private string GetGuideBubbleDailyCountKey(ulong accountId) { }

	// RVA: 0x46E3D64 Offset: 0x46E3D64 VA: 0x46E3D64
	public void SetMatchData(LIPMBAIFHEG data, ulong matchId, byte[] rawData) { }

	// RVA: 0x46E4930 Offset: 0x46E4930 VA: 0x46E4930
	private static string GetRootCacheDirectory() { }

	// RVA: 0x46E32D4 Offset: 0x46E32D4 VA: 0x46E32D4
	private static string GetAccountCacheDirectory(ulong accountId) { }

	// RVA: 0x46E213C Offset: 0x46E213C VA: 0x46E213C
	private static string GetMatchFilePath(ulong accountId, ulong matchId) { }

	// RVA: 0x46E4A1C Offset: 0x46E4A1C VA: 0x46E4A1C
	private static string GetAssistReviewInfoFilePath(ulong accountId, ulong matchId) { }

	// RVA: 0x46E4B18 Offset: 0x46E4B18 VA: 0x46E4B18
	private static void EnsureAccountCacheDirectory(ulong accountId) { }

	// RVA: 0x46E401C Offset: 0x46E401C VA: 0x46E401C
	private void SaveMatchFile(byte[] rawData, ulong matchId) { }

	// RVA: 0x46E13A4 Offset: 0x46E13A4 VA: 0x46E13A4
	private void LoadMostRecentMatchData() { }

	// RVA: 0x46E2238 Offset: 0x46E2238 VA: 0x46E2238
	private void LoadMatchFromFile(string filePath, ulong matchId) { }

	// RVA: 0x46E29F8 Offset: 0x46E29F8 VA: 0x46E29F8
	private UIModelBRMatchReview.AssistReviewInfo LoadAssistReviewInfo(ulong matchId) { }

	// RVA: 0x46E2BF0 Offset: 0x46E2BF0 VA: 0x46E2BF0
	private UIModelBRMatchReview.AssistReviewInfo GetOrCreateAssistReviewInfo(ulong matchId) { }

	// RVA: 0x46E2D24 Offset: 0x46E2D24 VA: 0x46E2D24
	private void SaveAssistReviewInfo(UIModelBRMatchReview.AssistReviewInfo info) { }

	// RVA: 0x46E2EF8 Offset: 0x46E2EF8 VA: 0x46E2EF8
	private void RefreshTodayBattleReportAssist(bool needRefreshAssistView = true) { }

	// RVA: 0x46E1020 Offset: 0x46E1020 VA: 0x46E1020
	private void CheckAndClearByVersionOnLogin() { }

	// RVA: 0x46E4C58 Offset: 0x46E4C58 VA: 0x46E4C58
	private static string GetMainVersionForCacheCheck(string version) { }

	// RVA: 0x46E4364 Offset: 0x46E4364 VA: 0x46E4364
	private void TrimToLimit() { }

	// RVA: 0x46E4D48 Offset: 0x46E4D48 VA: 0x46E4D48
	private void DeleteAllMatchFiles() { }

	// RVA: 0x46E4EFC Offset: 0x46E4EFC VA: 0x46E4EFC
	private int GetMaxStoredMatches() { }

	// RVA: 0x46E4B98 Offset: 0x46E4B98 VA: 0x46E4B98
	private static LIPMBAIFHEG DeserializeMatchData(byte[] bytes) { }

	// RVA: 0x46E1A00 Offset: 0x46E1A00 VA: 0x46E1A00
	private static uint FindLocalPlayerID(LIPMBAIFHEG matchData) { }

	// RVA: 0x46E4FD4 Offset: 0x46E4FD4 VA: 0x46E4FD4
	public void .ctor() { }

	// RVA: 0x46E4FE4 Offset: 0x46E4FE4 VA: 0x46E4FE4
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x46E4FEC Offset: 0x46E4FEC VA: 0x46E4FEC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class AssistReviewInfo // TypeDefIndex: 25455
{

	// Fields
	public string Version; // 0x10
	public ulong AccountID; // 0x18
	public ulong MatchID; // 0x20
	public long EndTime; // 0x28
	public long MatchDurationMs; // 0x30
	public uint GameMode; // 0x38
	public uint MatchMode; // 0x3C
	public bool GameAssistReviewRead; // 0x40

	// Methods

	// RVA: 0x46E4BF4 Offset: 0x46E4BF4 VA: 0x46E4BF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TodayReviewAssistInfo // TypeDefIndex: 25456
{

	// Fields
	public ulong MatchID; // 0x10
	public ulong EndMatchTimeStamp; // 0x18
	public long MatchDurationMs; // 0x20
	public uint GameMode; // 0x28
	public uint MatchMode; // 0x2C
	public bool PostReviewHasRead; // 0x30

	// Methods

	// RVA: 0x46E32CC Offset: 0x46E32CC VA: 0x46E32CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25457
{

	// Fields
	public static readonly UIModelBRMatchReview.<>c <>9; // 0x0
	public static Comparison<string> <>9__70_0; // 0x8

	// Methods

	// RVA: 0x46E4FF4 Offset: 0x46E4FF4 VA: 0x46E4FF4
	private static void .cctor() { }

	// RVA: 0x46E5058 Offset: 0x46E5058 VA: 0x46E5058
	public void .ctor() { }

	// RVA: 0x46E5060 Offset: 0x46E5060 VA: 0x46E5060
	internal int <TrimToLimit>b__70_0(string a, string b) { }
}
