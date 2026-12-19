// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSeasonYear : UIBaseModel // TypeDefIndex: 27139
{

	// Fields
	public const uint PropID_BRHistoryStatsRefreshed = 2;
	public const uint PropID_CSHistoryStatsRefreshed = 4;
	private uint m_CurSeasonYearId; // 0x1C
	private uint m_CurBRSeasonYearId; // 0x20
	private uint m_CurCSSeasonYearId; // 0x24
	private List<SeasonYearDesc> m_SeasonYearDescList; // 0x28
	private Dictionary<uint, SeasonYearDesc> m_SeasonYearDescDict; // 0x30
	private Dictionary<uint, uint[]> m_SeasonYearBRIdsDict; // 0x38
	private Dictionary<uint, uint[]> m_SeasonYearCSIdsDict; // 0x40
	private Dictionary<uint, uint> m_BeforeMatchHeroicCntDict; // 0x48
	private readonly Dictionary<ulong, UIModelSeasonYear.SeasonStatsHistory<CSPlayerStatHistory>> m_BRStatsHistories; // 0x50
	private readonly Dictionary<ulong, UIModelSeasonYear.SeasonStatsHistory<CSPlayerCSStatHistory>> m_CSStatsHistories; // 0x58
	private Dictionary<uint, PlayerHistorySeasonRankInfo> m_BRSeasonHisRankDict; // 0x60
	private Dictionary<uint, PlayerHistorySeasonRankInfo> m_CSSeasonHisRankDict; // 0x68
	private uint m_HistoryBeginBRId; // 0x70
	private uint m_HistoryBeginCSId; // 0x74
	private uint m_HistoryEndBRId; // 0x78
	private uint m_HistoryEndCSId; // 0x7C
	private List<string> m_SeasonYearNameList; // 0x80
	private ulong m_NewSeasonYearStartTimeStamp; // 0x88
	private readonly Dictionary<uint, RankCallsignAwardDesc> m_RankCallsignAwardDescByItem; // 0x90
	private readonly Dictionary<uint, List<RankCallsignAwardDesc>> m_RankCallsignAwardGroupDict; // 0x98
	private const string RankCallsignPreviewTrailShownKey = "{0}/RankCallsignPreviewTrail/{1}/{2}/{3}";
	private readonly Dictionary<ERanking.RankingType, int> m_DebugRankCallsignRankCntByMode; // 0xA0
	[CompilerGenerated]
	private bool <HasShowSeasonYearPopUp>k__BackingField; // 0xA8
	[CompilerGenerated]
	private bool <IsSeasonYearFirstIn>k__BackingField; // 0xA9

	// Properties
	public bool HasShowSeasonYearPopUp { get; set; }
	public bool IsSeasonYearFirstIn { get; set; }
	public uint CurSeasonYearId { get; set; }
	public uint CurBRSeasonYearId { get; set; }
	public uint CurCSSeasonYearId { get; set; }
	public List<string> SeasonYearNameList { get; }
	public List<SeasonYearDesc> SeasonYearDescList { get; }
	private static ulong SelfAccountId { get; }

	// Methods

	// RVA: 0x4CEDB2C Offset: 0x4CEDB2C VA: 0x4CEDB2C Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x4CEDB8C Offset: 0x4CEDB8C VA: 0x4CEDB8C
	public bool get_HasShowSeasonYearPopUp() { }

	[CompilerGenerated]
	// RVA: 0x4CEDB94 Offset: 0x4CEDB94 VA: 0x4CEDB94
	public void set_HasShowSeasonYearPopUp(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4CEDB9C Offset: 0x4CEDB9C VA: 0x4CEDB9C
	public bool get_IsSeasonYearFirstIn() { }

	[CompilerGenerated]
	// RVA: 0x4CEDBA4 Offset: 0x4CEDBA4 VA: 0x4CEDBA4
	public void set_IsSeasonYearFirstIn(bool value) { }

	// RVA: 0x4CEDBAC Offset: 0x4CEDBAC VA: 0x4CEDBAC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4CEDE28 Offset: 0x4CEDE28 VA: 0x4CEDE28
	public uint get_CurSeasonYearId() { }

	// RVA: 0x4CEDE80 Offset: 0x4CEDE80 VA: 0x4CEDE80
	public void set_CurSeasonYearId(uint value) { }

	// RVA: 0x4CEDEE8 Offset: 0x4CEDEE8 VA: 0x4CEDEE8
	public uint get_CurBRSeasonYearId() { }

	// RVA: 0x4CEDF48 Offset: 0x4CEDF48 VA: 0x4CEDF48
	public void set_CurBRSeasonYearId(uint value) { }

	// RVA: 0x4CEDFB0 Offset: 0x4CEDFB0 VA: 0x4CEDFB0
	public uint get_CurCSSeasonYearId() { }

	// RVA: 0x4CEE010 Offset: 0x4CEE010 VA: 0x4CEE010
	public void set_CurCSSeasonYearId(uint value) { }

	// RVA: 0x4CEE078 Offset: 0x4CEE078 VA: 0x4CEE078
	public List<string> get_SeasonYearNameList() { }

	// RVA: 0x4CEE0D8 Offset: 0x4CEE0D8 VA: 0x4CEE0D8
	public List<SeasonYearDesc> get_SeasonYearDescList() { }

	// RVA: 0x4CEE130 Offset: 0x4CEE130 VA: 0x4CEE130
	public SeasonYearDesc GetCurSeasonYearDesc() { }

	// RVA: 0x4CEE194 Offset: 0x4CEE194 VA: 0x4CEE194
	public SeasonYearDesc GetSeasonYearDesc(uint seasonYearId) { }

	// RVA: 0x4CEE250 Offset: 0x4CEE250 VA: 0x4CEE250
	public string GetSeasonYearTitleKey(uint seasonYearId) { }

	// RVA: 0x4CEE364 Offset: 0x4CEE364 VA: 0x4CEE364
	public uint[] GetSeasonYearBRIds(uint seasonYearId) { }

	// RVA: 0x4CEE420 Offset: 0x4CEE420 VA: 0x4CEE420
	public uint[] GetSeasonYearCSIds(uint seasonYearId) { }

	// RVA: 0x4CEE4DC Offset: 0x4CEE4DC VA: 0x4CEE4DC
	public bool IsCSSeasonInPastSeasonYear(uint seasonYearId, out uint csSeasonNum) { }

	// RVA: 0x4CEE638 Offset: 0x4CEE638 VA: 0x4CEE638
	public uint[] GetHisBRIds() { }

	// RVA: 0x4CEE7A4 Offset: 0x4CEE7A4 VA: 0x4CEE7A4
	public uint[] GetHisCSIds() { }

	// RVA: 0x4CEE910 Offset: 0x4CEE910 VA: 0x4CEE910
	public PlayerHistorySeasonRankInfo GetBRRankBySeasonId(uint seasonId) { }

	// RVA: 0x4CEE9D4 Offset: 0x4CEE9D4 VA: 0x4CEE9D4
	public PlayerHistorySeasonRankInfo GetCSRankBySeasonId(uint seasonId) { }

	// RVA: 0x4CEEA98 Offset: 0x4CEEA98 VA: 0x4CEEA98
	public bool TryGetHistorySeasonCertification(SeasonYearRankType rankType, uint seasonId, out ERatingLevel level, out float peakRating) { }

	// RVA: 0x4CEECD4 Offset: 0x4CEECD4 VA: 0x4CEECD4
	public List<RankingCertificationSummary> GetHistorySeasonCertifications(SeasonYearRankType rankType, uint seasonId) { }

	// RVA: 0x4CEEDB8 Offset: 0x4CEEDB8 VA: 0x4CEEDB8
	public JAOINJHFCPM ToCertificationMatchMode(SeasonYearRankType rankType) { }

	// RVA: 0x4CEEE2C Offset: 0x4CEEE2C VA: 0x4CEEE2C
	private PlayerHistorySeasonRankInfo GetHistoryRankInfo(SeasonYearRankType rankType, uint seasonId) { }

	// RVA: 0x4CEEEC4 Offset: 0x4CEEEC4 VA: 0x4CEEEC4
	public CSPlayerStatHistory GetBRStatHistoryBySeasonId(uint seasonId, ulong accountId = 0) { }

	// RVA: 0x4CEEF6C Offset: 0x4CEEF6C VA: 0x4CEEF6C
	public CSPlayerCSStatHistory GetCSStatHistoryBySeasonId(uint seasonId, ulong accountId = 0) { }

	// RVA: -1 Offset: -1
	private static T GetStatHistory<T>(Dictionary<ulong, UIModelSeasonYear.SeasonStatsHistory<T>> histories, uint seasonId, ulong accountId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E2270 Offset: 0x79E2270 VA: 0x79E2270
	|-UIModelSeasonYear.GetStatHistory<object>
	*/

	// RVA: -1 Offset: -1
	private static UIModelSeasonYear.SeasonStatsHistory<T> GetOrCreateStatsHistory<T>(Dictionary<ulong, UIModelSeasonYear.SeasonStatsHistory<T>> histories, ulong accountId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E1F0C Offset: 0x79E1F0C VA: 0x79E1F0C
	|-UIModelSeasonYear.GetOrCreateStatsHistory<object>
	|
	|-RVA: 0x79E2074 Offset: 0x79E2074 VA: 0x79E2074
	|-UIModelSeasonYear.GetOrCreateStatsHistory<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4CEF014 Offset: 0x4CEF014 VA: 0x4CEF014
	private static ulong get_SelfAccountId() { }

	// RVA: 0x4CEF0B8 Offset: 0x4CEF0B8 VA: 0x4CEF0B8
	private static ulong ResolveAccountId(ulong accountId) { }

	// RVA: 0x4CEF128 Offset: 0x4CEF128 VA: 0x4CEF128
	public List<ClientActivityDesc> GetSeasonYearTaskDesc(uint seasonYearId) { }

	// RVA: 0x4CEF3AC Offset: 0x4CEF3AC VA: 0x4CEF3AC
	public uint GetSeasonYearHeroicCnt(uint seasonYearId) { }

	// RVA: 0x4CEF528 Offset: 0x4CEF528 VA: 0x4CEF528
	public void RequestLocalPlayerHeroicInfo(bool needMasterSeasons = false) { }

	// RVA: 0x4CEF628 Offset: 0x4CEF628 VA: 0x4CEF628
	public int GetSeasonYearReachedHeroicCnt(uint seasonYearId, ERanking.RankingType mode) { }

	// RVA: 0x4CEF6A8 Offset: 0x4CEF6A8 VA: 0x4CEF6A8
	private int GetSeasonYearReachedRankCnt(uint seasonYearId, ERanking.RankingType mode, bool isMaster) { }

	// RVA: 0x4CEF89C Offset: 0x4CEF89C VA: 0x4CEF89C
	public int GetCurSeasonYearRankCnt(ERanking.RankingType mode) { }

	// RVA: 0x4CEF9D0 Offset: 0x4CEF9D0 VA: 0x4CEF9D0
	public uint GetRankCallsignRankStage(RankCallsignAwardDesc desc) { }

	// RVA: 0x4CEFAE0 Offset: 0x4CEFAE0 VA: 0x4CEFAE0
	public int GetRankCallsignPreviewRankCnt(RankCallsignAwardDesc desc) { }

	// RVA: 0x4CEFB88 Offset: 0x4CEFB88 VA: 0x4CEFB88
	public void DebugSetRankCallsignRankCnt(ERanking.RankingType mode, int rankCnt) { }

	// RVA: 0x4CEFC70 Offset: 0x4CEFC70 VA: 0x4CEFC70
	public List<uint> DebugPrepareRankCallsignRewardMock(bool reachedNextStage) { }

	// RVA: 0x4CF0478 Offset: 0x4CF0478 VA: 0x4CF0478
	public void ProcessRankCallsignAwardDesc(List<RankCallsignAwardDesc> descs) { }

	// RVA: 0x4CF05B0 Offset: 0x4CF05B0 VA: 0x4CF05B0
	private void RegisterRankCallsignAwardDesc(RankCallsignAwardDesc desc) { }

	// RVA: 0x4CF025C Offset: 0x4CF025C VA: 0x4CF025C
	public void DebugRegisterRankCallsignAwardDescs(List<RankCallsignAwardDesc> descs) { }

	// RVA: 0x4CF08A4 Offset: 0x4CF08A4 VA: 0x4CF08A4
	private void NotifyVaultRankCallsignChanged() { }

	// RVA: 0x4CF095C Offset: 0x4CF095C VA: 0x4CF095C
	public bool IsRankCallsignAwardItem(uint itemId) { }

	// RVA: 0x4CF0A14 Offset: 0x4CF0A14 VA: 0x4CF0A14
	public bool IsRankCallsignBannerItem(uint itemId) { }

	// RVA: 0x4CF0B98 Offset: 0x4CF0B98 VA: 0x4CF0B98
	public bool TryGetRankCallsignItemKind(uint itemId, out bool isBanner) { }

	// RVA: 0x4CF0D10 Offset: 0x4CF0D10 VA: 0x4CF0D10
	public void CollectRankCallsignAwardItemIds(List<uint> headPicIds, List<uint> bannerIds) { }

	// RVA: 0x4CF0C4C Offset: 0x4CF0C4C VA: 0x4CF0C4C
	public RankCallsignAwardDesc GetRankCallsignAwardDesc(uint itemId) { }

	// RVA: 0x4CF0F7C Offset: 0x4CF0F7C VA: 0x4CF0F7C
	public List<RankCallsignAwardDesc> GetRankCallsignAwardGroup(uint groupId) { }

	// RVA: 0x4CF1040 Offset: 0x4CF1040 VA: 0x4CF1040
	public int AppendRankCallsignAwardItems(uint groupId, List<BaseItemInfo> rewardItems) { }

	// RVA: 0x4CF12AC Offset: 0x4CF12AC VA: 0x4CF12AC
	private static void AppendRankCallsignAwardItem(List<BaseItemInfo> rewardItems, uint itemId) { }

	// RVA: 0x4CF1474 Offset: 0x4CF1474 VA: 0x4CF1474
	public List<RankCallsignAwardDesc> GetRankCallsignAwardGroupByItem(uint itemId) { }

	// RVA: 0x4CF14F4 Offset: 0x4CF14F4 VA: 0x4CF14F4
	private RankCallsignAwardDesc GetRankCallsignAwardDescByGroupSort(uint groupId, uint sortId) { }

	// RVA: 0x4CF11A0 Offset: 0x4CF11A0 VA: 0x4CF11A0
	public int GetRankCallsignCurTargetStageIndex(List<RankCallsignAwardDesc> group, int rankCnt) { }

	[IDTag(1)]
	// RVA: 0x4CF160C Offset: 0x4CF160C VA: 0x4CF160C
	public RankCallsignAwardProgressData GetRankCallsignAwardProgressData(uint itemId) { }

	[IDTag(0)]
	// RVA: 0x4CF167C Offset: 0x4CF167C VA: 0x4CF167C
	public RankCallsignAwardProgressData GetRankCallsignAwardProgressData(uint itemId, int displayRankCnt) { }

	// RVA: 0x4CF1810 Offset: 0x4CF1810 VA: 0x4CF1810
	public bool HasShownRankCallsignPreviewTrail(uint itemId, int rankCnt) { }

	// RVA: 0x4CF1AD8 Offset: 0x4CF1AD8 VA: 0x4CF1AD8
	public void MarkRankCallsignPreviewTrailShown(uint itemId, int rankCnt) { }

	// RVA: 0x4CF1DA4 Offset: 0x4CF1DA4 VA: 0x4CF1DA4
	public uint GetBeforeMatchHeroicCnt(uint seasonYearId) { }

	// RVA: 0x4CF1E68 Offset: 0x4CF1E68 VA: 0x4CF1E68
	public void SetBeforeMatchHeroicCnt(uint seasonYearId, uint heroicCnt) { }

	// RVA: 0x4CF1F2C Offset: 0x4CF1F2C VA: 0x4CF1F2C
	public bool CheckNeedPopSeasonYearWindow(uint seasonYearId) { }

	// RVA: 0x4CF1FC0 Offset: 0x4CF1FC0 VA: 0x4CF1FC0
	public void RequestHeroicCntInLobby() { }

	// RVA: 0x4CF21C8 Offset: 0x4CF21C8 VA: 0x4CF21C8
	public bool ShowSeasonYearChangeInLobby() { }

	// RVA: 0x4CF244C Offset: 0x4CF244C VA: 0x4CF244C
	public void MarkSeasonYearChangeShown() { }

	// RVA: 0x4CF25B4 Offset: 0x4CF25B4 VA: 0x4CF25B4
	public bool MatchRegisterTime() { }

	// RVA: 0x4CF267C Offset: 0x4CF267C VA: 0x4CF267C
	public bool CanClaimHeroicReward(uint seasonYearId) { }

	// RVA: 0x4CF28A0 Offset: 0x4CF28A0 VA: 0x4CF28A0
	public bool HasCrossedHeroicRewardThreshold(uint seasonYearId, uint oldCnt, uint newCnt) { }

	// RVA: 0x4CF2A54 Offset: 0x4CF2A54 VA: 0x4CF2A54
	public Nullable<uint> FindNextHeroicRewardThreshold(uint seasonYearId, uint heroicCnt) { }

	// RVA: 0x4CF2C7C Offset: 0x4CF2C7C VA: 0x4CF2C7C
	public int GetCurrentClaimRewardIndex(uint seasonYearId) { }

	// RVA: 0x4CF2E08 Offset: 0x4CF2E08 VA: 0x4CF2E08
	public bool CanClaimShareReward(uint seasonYearId) { }

	// RVA: 0x4CF2F0C Offset: 0x4CF2F0C VA: 0x4CF2F0C
	public bool ShowGiftIcon() { }

	// RVA: 0x4CF30AC Offset: 0x4CF30AC VA: 0x4CF30AC
	public bool ShowShareRedPointIcon(uint entranceId) { }

	// RVA: 0x4CF32B4 Offset: 0x4CF32B4 VA: 0x4CF32B4
	public void SetShareRedPointIconValueKey(uint entranceId) { }

	// RVA: 0x4CF347C Offset: 0x4CF347C VA: 0x4CF347C
	public UIBaseController OpenSeasonYearMatchResultController(uint seasonYearId, UIBaseController parentCtrl, Transform parent, SeasonYearScoreProgress scoreProgress) { }

	// RVA: 0x4CF37D4 Offset: 0x4CF37D4 VA: 0x4CF37D4
	private UISeasonYearMatchResultController OpenOldSeasonYearMatchResultController(Type controllerType, UIBaseController parentCtrl, Transform parent, uint seasonYearId, uint curHeroicCnt) { }

	// RVA: 0x4CF3928 Offset: 0x4CF3928 VA: 0x4CF3928
	public void RequestBRLastSeasonRank() { }

	// RVA: 0x4CF3C94 Offset: 0x4CF3C94 VA: 0x4CF3C94
	public void RequestCSLastSeasonRank() { }

	// RVA: 0x4CF4000 Offset: 0x4CF4000 VA: 0x4CF4000
	public void GetPlayerRankingHistorySeasonStats(uint seasonYearId, LoadingType loadingType = 0, ulong accountId = 0) { }

	// RVA: 0x4CF4600 Offset: 0x4CF4600 VA: 0x4CF4600
	public void GetPlayerCSRankingHistorySeasonStats(uint seasonYearId, LoadingType loadingType = 0, ulong accountId = 0) { }

	// RVA: 0x4CF4C04 Offset: 0x4CF4C04 VA: 0x4CF4C04
	public void UpdateDataIfNewSeason() { }

	// RVA: 0x4CF4F38 Offset: 0x4CF4F38 VA: 0x4CF4F38
	private void ProcessSeasonYearData(SeasonYearDesc seasonYearDesc) { }

	// RVA: 0x4CF4CEC Offset: 0x4CF4CEC VA: 0x4CF4CEC
	private void ProcessCurSeasonYearData(SeasonYearDesc seasonYearDesc) { }

	// RVA: 0x4CF50B0 Offset: 0x4CF50B0 VA: 0x4CF50B0
	public void ProcessSeasonYearDesc(CSGetSeasonYearDescRes desc) { }

	// RVA: 0x4CEF350 Offset: 0x4CEF350 VA: 0x4CEF350
	public void DebugLog(string msg) { }

	// RVA: 0x4CF5650 Offset: 0x4CF5650 VA: 0x4CF5650
	public void .ctor() { }

	// RVA: 0x4CF59F4 Offset: 0x4CF59F4 VA: 0x4CF59F4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SeasonStatsHistory<T> // TypeDefIndex: 27133
{

	// Fields
	public readonly HashSet<uint> FetchedSeasonYears; // 0x0
	public readonly Dictionary<uint, T> StatsBySeason; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C3C94 Offset: 0x85C3C94 VA: 0x85C3C94
	|-UIModelSeasonYear.SeasonStatsHistory<object>..ctor
	|
	|-RVA: 0x85C3DC0 Offset: 0x85C3DC0 VA: 0x85C3DC0
	|-UIModelSeasonYear.SeasonStatsHistory<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27134
{

	// Fields
	public static readonly UIModelSeasonYear.<>c <>9; // 0x0
	public static Comparison<RankCallsignAwardDesc> <>9__80_0; // 0x8
	public static Comparison<SeasonYearDesc> <>9__122_0; // 0x10

	// Methods

	// RVA: 0x4CF59FC Offset: 0x4CF59FC VA: 0x4CF59FC
	private static void .cctor() { }

	// RVA: 0x4CF5A60 Offset: 0x4CF5A60 VA: 0x4CF5A60
	public void .ctor() { }

	// RVA: 0x4CF5A68 Offset: 0x4CF5A68 VA: 0x4CF5A68
	internal int <RegisterRankCallsignAwardDesc>b__80_0(RankCallsignAwardDesc a, RankCallsignAwardDesc b) { }

	// RVA: 0x4CF5A94 Offset: 0x4CF5A94 VA: 0x4CF5A94
	internal int <ProcessSeasonYearDesc>b__122_0(SeasonYearDesc a, SeasonYearDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass115_0 // TypeDefIndex: 27135
{

	// Fields
	public UIModelSeasonYear <>4__this; // 0x10
	public ulong accountId; // 0x18
	public UIModelSeasonYear.SeasonStatsHistory<CSPlayerStatHistory> cache; // 0x20
	public uint season; // 0x28
	public Func<CSPlayerStatHistory, bool> <>9__1; // 0x30

	// Methods

	// RVA: 0x4CF3C8C Offset: 0x4CF3C8C VA: 0x4CF3C8C
	public void .ctor() { }

	// RVA: 0x4CF5AC0 Offset: 0x4CF5AC0 VA: 0x4CF5AC0
	internal void <RequestBRLastSeasonRank>b__0(HttpErrorCode error, object response) { }

	// RVA: 0x4CF5CD0 Offset: 0x4CF5CD0 VA: 0x4CF5CD0
	internal bool <RequestBRLastSeasonRank>b__1(CSPlayerStatHistory h) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 27136
{

	// Fields
	public UIModelSeasonYear <>4__this; // 0x10
	public ulong accountId; // 0x18
	public UIModelSeasonYear.SeasonStatsHistory<CSPlayerCSStatHistory> cache; // 0x20
	public uint season; // 0x28
	public Func<CSPlayerCSStatHistory, bool> <>9__1; // 0x30

	// Methods

	// RVA: 0x4CF3FF8 Offset: 0x4CF3FF8 VA: 0x4CF3FF8
	public void .ctor() { }

	// RVA: 0x4CF5D04 Offset: 0x4CF5D04 VA: 0x4CF5D04
	internal void <RequestCSLastSeasonRank>b__0(HttpErrorCode error, object response) { }

	// RVA: 0x4CF5F14 Offset: 0x4CF5F14 VA: 0x4CF5F14
	internal bool <RequestCSLastSeasonRank>b__1(CSPlayerCSStatHistory h) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass117_0 // TypeDefIndex: 27137
{

	// Fields
	public UIModelSeasonYear.SeasonStatsHistory<CSPlayerStatHistory> statsHistory; // 0x10
	public uint seasonYearId; // 0x18
	public bool isSelf; // 0x1C
	public UIModelSeasonYear <>4__this; // 0x20

	// Methods

	// RVA: 0x4CF45F8 Offset: 0x4CF45F8 VA: 0x4CF45F8
	public void .ctor() { }

	// RVA: 0x4CF5F48 Offset: 0x4CF5F48 VA: 0x4CF5F48
	internal void <GetPlayerRankingHistorySeasonStats>b__0(HttpErrorCode errodCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass118_0 // TypeDefIndex: 27138
{

	// Fields
	public UIModelSeasonYear.SeasonStatsHistory<CSPlayerCSStatHistory> statsHistory; // 0x10
	public uint seasonYearId; // 0x18
	public bool isSelf; // 0x1C
	public UIModelSeasonYear <>4__this; // 0x20

	// Methods

	// RVA: 0x4CF4BFC Offset: 0x4CF4BFC VA: 0x4CF4BFC
	public void .ctor() { }

	// RVA: 0x4CF62CC Offset: 0x4CF62CC VA: 0x4CF62CC
	internal void <GetPlayerCSRankingHistorySeasonStats>b__0(HttpErrorCode errodCode, object res) { }
}
