// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWorkshopAchievement : UIBaseModel // TypeDefIndex: 27497
{

	// Fields
	public const uint PropID_AchievementsChanged = 2;
	public const uint PropID_MatchCompletedAchievementsChanged = 4;
	private const double REQUEST_CD_SECONDS = 60;
	private const string UNVIEWED_ACHIEVEMENTS_KEY_PREFIX = "WorkshopAchievement_Unviewed_";
	private readonly Dictionary<string, CSGetWorkshopAchievementsRes> m_Cache; // 0x20
	private readonly Dictionary<string, ulong> m_RequestIDs; // 0x28
	private readonly Dictionary<string, double> m_LastRequestTime; // 0x30
	private readonly HashSet<string> m_PendingWorkshopCodes; // 0x38
	private readonly Dictionary<string, Dictionary<ulong, WorkshopAchievementProgress>> m_CompletedAchievements; // 0x40
	private readonly List<WorkshopCompletedAchievementInfo> m_NewlyCompletedAchievements; // 0x48
	private ulong m_NextRequestID; // 0x50

	// Properties
	public IList<WorkshopCompletedAchievementInfo> NewlyCompletedAchievements { get; }

	// Methods

	// RVA: 0x4E2F9AC Offset: 0x4E2F9AC VA: 0x4E2F9AC
	public IList<WorkshopCompletedAchievementInfo> get_NewlyCompletedAchievements() { }

	// RVA: 0x4E2FA34 Offset: 0x4E2FA34 VA: 0x4E2FA34
	public void ClearMatchCompletedAchievements() { }

	// RVA: 0x4E2FADC Offset: 0x4E2FADC VA: 0x4E2FADC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4E2FB3C Offset: 0x4E2FB3C VA: 0x4E2FB3C
	public static string GetAchievementWorkshopCode(SceneEditSlotInfo info) { }

	// RVA: 0x4E2FBFC Offset: 0x4E2FBFC VA: 0x4E2FBFC
	private static string GetCacheKey(string workshopCode, string language) { }

	// RVA: 0x4E2FCA8 Offset: 0x4E2FCA8 VA: 0x4E2FCA8
	public CSGetWorkshopAchievementsRes GetAchievementsFromCache(string workshopCode, string language) { }

	// RVA: 0x4E2FD94 Offset: 0x4E2FD94 VA: 0x4E2FD94
	public bool HasUnviewedAchievements(string workshopCode) { }

	// RVA: 0x4E2FEB8 Offset: 0x4E2FEB8 VA: 0x4E2FEB8
	public bool HasUnviewedAchievement(string workshopCode, ulong achievementID) { }

	// RVA: 0x4E2FFE4 Offset: 0x4E2FFE4 VA: 0x4E2FFE4
	private static HashSet<string> GetUnviewedAchievementIDs(string workshopCode) { }

	// RVA: 0x4E30188 Offset: 0x4E30188 VA: 0x4E30188
	public void MarkAchievementsViewed(string workshopCode) { }

	// RVA: 0x4E30298 Offset: 0x4E30298 VA: 0x4E30298
	public void UpdateCompletedAchievements(IList<WorkshopCompletedAchievementInfo> achievements) { }

	// RVA: 0x4E30C28 Offset: 0x4E30C28 VA: 0x4E30C28
	private static void MergeCompletedProgress(WorkshopAchievementProgress progress, ulong targetProgress, long completedAt, string labelKey) { }

	// RVA: 0x4E30D50 Offset: 0x4E30D50 VA: 0x4E30D50
	private void ApplyCompletedAchievements(string workshopCode, CSGetWorkshopAchievementsRes data) { }

	// RVA: 0x4E3100C Offset: 0x4E3100C VA: 0x4E3100C
	public void GetWorkshopAchievements(CSGetWorkshopAchievementsReq request, bool forceRefresh = false) { }

	// RVA: 0x4E30B34 Offset: 0x4E30B34 VA: 0x4E30B34
	private void InvalidateAchievementLists() { }

	// RVA: 0x4E3156C Offset: 0x4E3156C VA: 0x4E3156C Slot: 13
	public override void ClearCache() { }

	// RVA: 0x4E31618 Offset: 0x4E31618 VA: 0x4E31618 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4E316A4 Offset: 0x4E316A4 VA: 0x4E316A4
	public void .ctor() { }

	// RVA: 0x4E318C4 Offset: 0x4E318C4 VA: 0x4E318C4
	public void <>iFixBaseProxy_ClearCache() { }

	// RVA: 0x4E318CC Offset: 0x4E318CC VA: 0x4E318CC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 27496
{

	// Fields
	public UIModelWorkshopAchievement <>4__this; // 0x10
	public string key; // 0x18
	public ulong requestID; // 0x20
	public CSGetWorkshopAchievementsReq req; // 0x28

	// Methods

	// RVA: 0x4E31564 Offset: 0x4E31564 VA: 0x4E31564
	public void .ctor() { }

	// RVA: 0x4E318D4 Offset: 0x4E318D4 VA: 0x4E318D4
	internal void <GetWorkshopAchievements>b__0(HttpErrorCode errorCode, object res) { }
}
