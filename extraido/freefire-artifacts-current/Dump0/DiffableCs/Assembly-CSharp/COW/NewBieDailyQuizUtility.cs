// Dll : Assembly-CSharp.dll
// Namespace: COW
internal static class NewBieDailyQuizUtility // TypeDefIndex: 22807
{

	// Fields
	private const int RefreshHour = 4;
	private static readonly DateTime RegionUtcStartTime; // 0x0
	private const int RewardTypeItem = 1;
	private const int RewardTypeCoins = 2;

	// Methods

	// RVA: 0x3C6DF34 Offset: 0x3C6DF34 VA: 0x3C6DF34
	public static EInventory.AwardType GetRewardAwardType(RookieAnswer quizData) { }

	// RVA: 0x3C6DFB4 Offset: 0x3C6DFB4 VA: 0x3C6DFB4
	public static uint GetRewardItemId(RookieAnswer quizData) { }

	// RVA: 0x3C6CCD8 Offset: 0x3C6CCD8 VA: 0x3C6CCD8
	public static BaseItemInfo CreateRewardItem(RookieAnswer quizData) { }

	// RVA: 0x3C6C2E4 Offset: 0x3C6C2E4 VA: 0x3C6C2E4
	public static string GetDisplayText(string content) { }

	// RVA: 0x3C6E0B4 Offset: 0x3C6E0B4 VA: 0x3C6E0B4
	public static int GetCurrentQuestionDay() { }

	// RVA: 0x3C6E320 Offset: 0x3C6E320 VA: 0x3C6E320
	public static string GetCurrentQuestionDate() { }

	// RVA: 0x3C6E1CC Offset: 0x3C6E1CC VA: 0x3C6E1CC
	private static DateTime GetQuestionDateTime(ulong timestamp) { }

	[IDTag(1)]
	// RVA: 0x3C6E500 Offset: 0x3C6E500 VA: 0x3C6E500
	public static ulong GetRefreshTimestamp(ulong timestamp) { }

	// RVA: 0x3C6E440 Offset: 0x3C6E440 VA: 0x3C6E440
	public static long GetServerTimezoneOffset() { }

	[IDTag(0)]
	// RVA: 0x3C6E5B0 Offset: 0x3C6E5B0 VA: 0x3C6E5B0
	private static ulong GetRefreshTimestamp(ulong timestamp, long serverTimezoneOffset) { }

	// RVA: 0x3C6E7A8 Offset: 0x3C6E7A8 VA: 0x3C6E7A8
	private static void .cctor() { }
}
