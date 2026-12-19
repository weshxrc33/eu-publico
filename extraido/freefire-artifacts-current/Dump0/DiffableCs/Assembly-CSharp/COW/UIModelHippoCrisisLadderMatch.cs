// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelHippoCrisisLadderMatch : UIBaseModel // TypeDefIndex: 26155
{

	// Fields
	public const uint PropID_HCRankInfoRefreshed = 2;
	public const uint PropID_HCSeasonInfoRefreshed = 4;
	public const uint PropID_HCSeasonStatsRefresh = 8;
	private Dictionary<uint, LadderLevelData> m_HCLadderLevelDataDic; // 0x20
	private List<LadderLevelData> m_HCLadderLevelDataList; // 0x28
	private List<LadderLevelData> m_HCExhibitLevelDataList; // 0x30
	private CSPlayerHippoRankingInfoRes m_CurrentRankInfo; // 0x38
	public CSPlayerHippoRankingSeasonStatsRes CurSelfHippoRankingSeasonStats; // 0x40
	public uint MaxHCRank; // 0x48
	private CSGetCurrentOrRecentHippoRankingSeasonConfigRes m_CurrentOrRecentHippoRankingSeasonConfig; // 0x50
	private uint m_CurOwnTotalValue; // 0x58
	private bool m_CanRequestCurTotalValue; // 0x5C
	private bool m_CanRequestHippoRankingSeasonStats; // 0x5D
	public List<LadderLevelData> RankUpRewardList; // 0x60
	private CDTimeData m_CdRankInfoTimeData; // 0x68
	private int m_CdOfReqRankInfo; // 0x70

	// Properties
	public List<LadderLevelData> HCLadderLevelDataList { get; }
	public List<LadderLevelData> HCExhibitLevelDataList { get; }
	public CSPlayerHippoRankingInfoRes CurrentRankInfo { get; }
	public uint CurOwnTotalValue { get; }
	public bool ShowRankUpReward { get; }

	// Methods

	// RVA: 0x4906B40 Offset: 0x4906B40 VA: 0x4906B40
	public List<LadderLevelData> get_HCLadderLevelDataList() { }

	// RVA: 0x4906BA0 Offset: 0x4906BA0 VA: 0x4906BA0
	public List<LadderLevelData> get_HCExhibitLevelDataList() { }

	// RVA: 0x4906C00 Offset: 0x4906C00 VA: 0x4906C00
	public CSPlayerHippoRankingInfoRes get_CurrentRankInfo() { }

	// RVA: 0x4906CB8 Offset: 0x4906CB8 VA: 0x4906CB8
	public uint get_CurOwnTotalValue() { }

	// RVA: 0x4906FB0 Offset: 0x4906FB0 VA: 0x4906FB0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4907010 Offset: 0x4907010 VA: 0x4907010 Slot: 4
	public override void Init() { }

	// RVA: 0x4907074 Offset: 0x4907074 VA: 0x4907074 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x49071D0 Offset: 0x49071D0 VA: 0x49071D0
	public void ProcessSeasonInfoConfig(CSGetCurrentOrRecentHippoRankingSeasonConfigRes seasonConfig) { }

	// RVA: 0x4907868 Offset: 0x4907868 VA: 0x4907868
	public bool IsCurrentSeasonOpen() { }

	// RVA: 0x490794C Offset: 0x490794C VA: 0x490794C
	public HippoCrisisSeasonInfoDesc GetCurrentSeasonInfo() { }

	// RVA: 0x490725C Offset: 0x490725C VA: 0x490725C
	public void SetCurSeasonHippoCrisisLevelData(uint seasonId) { }

	// RVA: 0x4907524 Offset: 0x4907524 VA: 0x4907524
	public void SetSeasonAwardConfig(CSGetCurrentOrRecentHippoRankingSeasonConfigRes seasonConfig) { }

	// RVA: 0x49079FC Offset: 0x49079FC VA: 0x49079FC
	public bool get_ShowRankUpReward() { }

	// RVA: 0x4907A84 Offset: 0x4907A84 VA: 0x4907A84
	public void InitRankUpRewardData(uint rank_before, uint rank_after) { }

	// RVA: 0x4907C48 Offset: 0x4907C48 VA: 0x4907C48
	public void AfterHippoCrisisLadderMatch(MatchIncome incomeData) { }

	// RVA: 0x4907D6C Offset: 0x4907D6C VA: 0x4907D6C
	public void RequestGetHCRankingsInfo(bool immediately = false) { }

	// RVA: 0x4907FC0 Offset: 0x4907FC0 VA: 0x4907FC0
	public void RequestGetPlayerRankingSeasonStats(LoadingType loadingType = 0) { }

	// RVA: 0x4906DC4 Offset: 0x4906DC4 VA: 0x4906DC4
	public void RequestHippoCrisisInventoryTotalValue() { }

	// RVA: 0x49081B4 Offset: 0x49081B4 VA: 0x49081B4
	public uint GetHCLadderMatchNextShowRank(uint curRank) { }

	// RVA: 0x4908388 Offset: 0x4908388 VA: 0x4908388
	public ResourceID GetHCRankIcon(int rank, LadderRankIconType iconType = 1) { }

	// RVA: 0x4908484 Offset: 0x4908484 VA: 0x4908484
	public List<LadderLevelData> GetLevelDataByRankGroup(uint rankGroup) { }

	// RVA: 0x49085AC Offset: 0x49085AC VA: 0x49085AC
	public int GetUnlockLevel(bool isMember = false, bool isMemberGuest = false) { }

	// RVA: 0x49086F8 Offset: 0x49086F8 VA: 0x49086F8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4908830 Offset: 0x4908830 VA: 0x4908830
	private void <RequestGetHCRankingsInfo>b__36_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x490899C Offset: 0x490899C VA: 0x490899C
	private void <RequestGetPlayerRankingSeasonStats>b__37_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4908A90 Offset: 0x4908A90 VA: 0x4908A90
	private void <RequestHippoCrisisInventoryTotalValue>b__38_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4908B8C Offset: 0x4908B8C VA: 0x4908B8C
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4908B94 Offset: 0x4908B94 VA: 0x4908B94
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 26154
{

	// Fields
	public uint rankGroup; // 0x10

	// Methods

	// RVA: 0x49085A4 Offset: 0x49085A4 VA: 0x49085A4
	public void .ctor() { }

	// RVA: 0x4908B9C Offset: 0x4908B9C VA: 0x4908B9C
	internal bool <GetLevelDataByRankGroup>b__0(LadderLevelData l) { }
}
