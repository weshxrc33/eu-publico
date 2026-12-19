// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelClanWarChampionship : UIBaseModel // TypeDefIndex: 25635
{

	// Fields
	public const uint PropID_ChampionshipInfo = 2;
	public const uint PropID_MatchPoolInfo = 4;
	public const uint PropID_Stage_Change = 8;
	public const uint PropID_MatchHistoryReady = 16;
	public const uint PropID_PreviousMatchHistoryReady = 32;
	public const string INPAGE_CLANWARCHAMPIONSHIP_CHANGE_SHOWED = "INPAGE_CLANWARCAHMPIONSHIP_CHANGE_SHOWED_{0}_{1}";
	public const string LOBBY_CLANWARCHAMPIONSHIP_AUTOTASK_SHOWED = "LOBBY_CLANWARCAHMPIONSHIP_AUTOTASK_SHOWED_{0}_{1}_{2}";
	public const string CLAN_INTERNAL_CLANWARCHAMPIONSHIP_SHOWED = "CLAN_INTERNAL_CLANWARCHAMPIONSHIP_SHOWED_{0}_{1}_{2}";
	public const string PREFS_ACCOUNT_CLANWARCHAMPIONSHIP_TOPHISTORY = "CLANWARCAHMPIONSHIP_TOPHISTORY_{0}";
	public const string PREFS_ACCOUNT_CLANWARCAHMPIONSHIP_TOPHISTORY = "CLANWAR_TOPHISTORYCAHMPIONSHIP_{0}";
	private List<TournamentMemberInfo> m_ListIndividualTop3; // 0x20
	private List<GuildWarTournamentDesc> m_GuildWarChampionshipDescs; // 0x28
	private List<GuildWarMemberStats> m_MatchHistoryList; // 0x30
	private Dictionary<uint, GuildWarPlayerTitleInfo> m_DictIdToClanTitles; // 0x38
	private bool m_HasReceivedNewGuildTitleTcp; // 0x40
	private int m_CurHistoryScore; // 0x44
	private string m_CurHistoryRecord; // 0x48
	private string m_PrefsHistoryRecord; // 0x50
	private string[] m_PrefsHistoryRecordArray; // 0x58
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x60
	private bool m_HasRequestEliminatorInfo; // 0x68
	private bool m_HasRequestMatchHistory; // 0x69
	private ulong m_LastRequestInfoTime; // 0x70
	private ulong m_LastRequestMatchHistory; // 0x78
	private const uint m_RequestCd = 10;
	public const int INVALID_SCORE = -1;
	public bool GetQualifierResult; // 0x80
	public bool HasRequestLeaderBoard; // 0x81
	public string TournamentOpeningTime; // 0x88
	public uint TournamentAdvancedRoundId; // 0x90
	public bool InUpdateTournamentAdvancedRoundId; // 0x94
	private List<GuildWarMemberStats> m_PreviousMatchHistoryList; // 0x98
	private bool m_HasRequestPreviousMatchHistory; // 0xA0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xA8
	private ClanWarChampionshipStage m_CurrentStage; // 0xB0
	private List<GuildWarPointParamDesc> m_GuideWarTournamentPointDescList; // 0xB8
	private bool m_AlreadyRequestMatchResultLeaderInfo; // 0xC0

	// Properties
	public bool HasReceivedNewTitleTcp { get; }
	public bool HasRequestPreviousMatchHistory { get; }
	private UIModelLeaderBoard ModelLeaderBoard { get; }
	public ClanWarChampionshipStage CurrentStage { get; }
	public bool HasRequestEliminatorInfo { get; }
	public bool ClanWarChampionshipEnable { get; }
	public bool EliminatorOpen { get; }
	public bool EliminatorMatchOpen { get; }
	public List<GuildWarPointParamDesc> GuideWarTournamentPointDescList { get; }
	public List<GuildWarTournamentDesc> GuildWarChampionshipDescs { get; }
	public uint MaxRoundId { get; }
	public bool AlreadyRequestMatchResultLeaderInfo { get; set; }

	// Methods

	// RVA: 0x4763BB4 Offset: 0x4763BB4 VA: 0x4763BB4
	public bool get_HasReceivedNewTitleTcp() { }

	// RVA: 0x4763C14 Offset: 0x4763C14 VA: 0x4763C14
	public bool get_HasRequestPreviousMatchHistory() { }

	// RVA: 0x4763C74 Offset: 0x4763C74 VA: 0x4763C74 Slot: 4
	public override void Init() { }

	// RVA: 0x4763CE8 Offset: 0x4763CE8 VA: 0x4763CE8
	private UIModelLeaderBoard get_ModelLeaderBoard() { }

	// RVA: 0x4763DB4 Offset: 0x4763DB4 VA: 0x4763DB4
	public ClanWarChampionshipStage get_CurrentStage() { }

	// RVA: 0x4763E0C Offset: 0x4763E0C VA: 0x4763E0C
	public bool get_HasRequestEliminatorInfo() { }

	// RVA: 0x4763E64 Offset: 0x4763E64 VA: 0x4763E64
	public bool get_ClanWarChampionshipEnable() { }

	// RVA: 0x47647A0 Offset: 0x47647A0 VA: 0x47647A0
	public bool get_EliminatorOpen() { }

	// RVA: 0x47648EC Offset: 0x47648EC VA: 0x47648EC
	public bool get_EliminatorMatchOpen() { }

	// RVA: 0x4764A30 Offset: 0x4764A30 VA: 0x4764A30
	public List<GuildWarPointParamDesc> get_GuideWarTournamentPointDescList() { }

	// RVA: 0x4764A90 Offset: 0x4764A90 VA: 0x4764A90
	public List<GuildWarTournamentDesc> get_GuildWarChampionshipDescs() { }

	// RVA: 0x4764AF0 Offset: 0x4764AF0 VA: 0x4764AF0
	public uint get_MaxRoundId() { }

	// RVA: 0x4764BB4 Offset: 0x4764BB4 VA: 0x4764BB4
	public bool get_AlreadyRequestMatchResultLeaderInfo() { }

	// RVA: 0x4764C0C Offset: 0x4764C0C VA: 0x4764C0C
	public void set_AlreadyRequestMatchResultLeaderInfo(bool value) { }

	// RVA: 0x4764C6C Offset: 0x4764C6C VA: 0x4764C6C
	public void OnStartMatch() { }

	// RVA: 0x4764E24 Offset: 0x4764E24 VA: 0x4764E24
	public void RequestClanWarChampionshipResultMatch() { }

	// RVA: 0x4765450 Offset: 0x4765450 VA: 0x4765450 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47654B0 Offset: 0x47654B0 VA: 0x47654B0
	public bool IsClanWarChampionshipEliminatorOpen() { }

	// RVA: 0x4765528 Offset: 0x4765528 VA: 0x4765528
	public bool CheckSelfClanWarChampionshipEnablePlay() { }

	// RVA: 0x47656E4 Offset: 0x47656E4 VA: 0x47656E4
	public bool CheckMemberClanWarChampionshipEnablePlay() { }

	// RVA: 0x4765674 Offset: 0x4765674 VA: 0x4765674
	private bool CheckLevelSatisfy(uint level) { }

	// RVA: 0x47659A0 Offset: 0x47659A0 VA: 0x47659A0
	public int GetUnlockLevel() { }

	// RVA: 0x4765A54 Offset: 0x4765A54 VA: 0x4765A54
	public bool CheckIfOut() { }

	// RVA: 0x4765B88 Offset: 0x4765B88 VA: 0x4765B88
	public void InitGuildWarTournamentOpenInfo(CSGuildWarBasicInfoRes res) { }

	// RVA: 0x4765D2C Offset: 0x4765D2C VA: 0x4765D2C
	public void CheckClanWarChampionshipSlapNeedProto() { }

	// RVA: 0x47664E4 Offset: 0x47664E4 VA: 0x47664E4
	public string GetTournamentAdvanceKey() { }

	// RVA: 0x4766640 Offset: 0x4766640 VA: 0x4766640
	public GuildWarTournamentDesc GetChampionshipDescByRoundId(int roundId) { }

	// RVA: 0x4766710 Offset: 0x4766710 VA: 0x4766710
	private void RefreshEliminatorRoundResult() { }

	// RVA: 0x47669E0 Offset: 0x47669E0 VA: 0x47669E0
	public void RefreshQualifierResult() { }

	// RVA: 0x4765034 Offset: 0x4765034 VA: 0x4765034
	public void RequestClanWarChampionshipEliminatorInfo(bool force = false) { }

	// RVA: 0x4766A78 Offset: 0x4766A78 VA: 0x4766A78
	public void ResetMatchHistoryCd() { }

	// RVA: 0x4766AD8 Offset: 0x4766AD8 VA: 0x4766AD8
	public void RequestMatchHistory(bool force = false) { }

	// RVA: 0x4766EC8 Offset: 0x4766EC8 VA: 0x4766EC8
	public void RequestPreviousRoundMatchHistory(bool force = false) { }

	// RVA: 0x47672D4 Offset: 0x47672D4 VA: 0x47672D4
	public bool HasParticipatedInPreviousRound() { }

	// RVA: 0x4767378 Offset: 0x4767378 VA: 0x4767378
	public List<GuildWarMemberStats> GetMatchHistoryList(int maxNumber) { }

	// RVA: 0x476743C Offset: 0x476743C VA: 0x476743C
	public int GetRoundSelfScore() { }

	// RVA: 0x4767708 Offset: 0x4767708 VA: 0x4767708
	public string GetLastRoundResultPlayerPrefsKey() { }

	// RVA: 0x476785C Offset: 0x476785C VA: 0x476785C
	public string GetLimitedEventStartPlayerPrefsKey() { }

	// RVA: 0x47679B0 Offset: 0x47679B0 VA: 0x47679B0
	public string GetLobbyPopupKey() { }

	// RVA: 0x4767AFC Offset: 0x4767AFC VA: 0x4767AFC
	public string GetClanInternalPopupKey() { }

	// RVA: 0x4767C48 Offset: 0x4767C48 VA: 0x4767C48
	public string GetClanInternalPrewarmupRedPointKey() { }

	// RVA: 0x4767D94 Offset: 0x4767D94 VA: 0x4767D94
	public bool IsPromotedToCurrentRound() { }

	// RVA: 0x4765F8C Offset: 0x4765F8C VA: 0x4765F8C
	public bool CheckLobbyPopupTime() { }

	// RVA: 0x4766108 Offset: 0x4766108 VA: 0x4766108
	public bool CheckClanInternalPopupTime() { }

	// RVA: 0x4766084 Offset: 0x4766084 VA: 0x4766084
	public bool IsLobbyFirstRound() { }

	// RVA: 0x4766200 Offset: 0x4766200 VA: 0x4766200
	public bool IsClanInternalFirstRound() { }

	// RVA: 0x4767E14 Offset: 0x4767E14 VA: 0x4767E14
	private void UpdateCurHistoryRecord() { }

	// RVA: 0x47681AC Offset: 0x47681AC VA: 0x47681AC
	private void UpdatePrefsHistoryRecord() { }

	// RVA: 0x476835C Offset: 0x476835C VA: 0x476835C
	public bool HasNewHistoryRecord() { }

	// RVA: 0x4768590 Offset: 0x4768590 VA: 0x4768590
	public bool IsHistoryMatch(string matchTime) { }

	// RVA: 0x4768680 Offset: 0x4768680 VA: 0x4768680
	public void RecordHistoryRecordPrefs() { }

	// RVA: 0x476881C Offset: 0x476881C VA: 0x476881C
	public bool HasMatchHistory() { }

	// RVA: 0x47688B4 Offset: 0x47688B4 VA: 0x47688B4
	private void IndividualTop3_ProcessMemberInfo(List<TournamentMemberInfo> infos) { }

	// RVA: 0x4768C2C Offset: 0x4768C2C VA: 0x4768C2C
	public TournamentMemberInfo IndividualTop3_GetInfoByRank(int rank) { }

	// RVA: 0x4766278 Offset: 0x4766278 VA: 0x4766278
	public void RefreshTournamentPrewarmupRedPoint() { }

	// RVA: 0x4768F18 Offset: 0x4768F18 VA: 0x4768F18
	public void RefreshTournamentAdvancedRedPoint() { }

	// RVA: 0x4769514 Offset: 0x4769514 VA: 0x4769514
	public void ResponseUpdateTournamentRedPointForQualifier() { }

	// RVA: 0x4769694 Offset: 0x4769694 VA: 0x4769694
	public void ResponseUpdateTournamentRedPointForEliminator(uint notifyId) { }

	// RVA: 0x4763F84 Offset: 0x4763F84 VA: 0x4763F84
	public void RefreshStage(bool notifyStageChange = true) { }

	// RVA: 0x4769830 Offset: 0x4769830 VA: 0x4769830
	public void OnClanChange(bool joinNew = false) { }

	// RVA: 0x4769A14 Offset: 0x4769A14 VA: 0x4769A14
	public GuildWarPlayerTitleInfo FindTitleByTitleId(uint titleId) { }

	// RVA: 0x4769AD0 Offset: 0x4769AD0 VA: 0x4769AD0
	public void ProcessTitles(GuildWarPlayerTitleInfo title) { }

	// RVA: 0x4769B88 Offset: 0x4769B88 VA: 0x4769B88
	public GuildWarTitleInfo GetTopClanWarTitleInfo() { }

	// RVA: 0x4769FB8 Offset: 0x4769FB8 VA: 0x4769FB8
	public GuildWarPlayerTitleInfo GetTopClanWarPlayerTitleInfo() { }

	// RVA: 0x4769C6C Offset: 0x4769C6C VA: 0x4769C6C
	public List<GuildWarPlayerTitleInfo> GetSortedClanTitleInfoList() { }

	// RVA: 0x476A0C8 Offset: 0x476A0C8 VA: 0x476A0C8
	private int SortClanTitleInfo(GuildWarPlayerTitleInfo x, GuildWarPlayerTitleInfo y) { }

	// RVA: 0x476A230 Offset: 0x476A230 VA: 0x476A230
	public void RefreshTournamentOpeningTime() { }

	// RVA: 0x476A3A8 Offset: 0x476A3A8 VA: 0x476A3A8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x476A424 Offset: 0x476A424 VA: 0x476A424
	public void .ctor() { }

	// RVA: 0x476A688 Offset: 0x476A688 VA: 0x476A688
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x476A690 Offset: 0x476A690 VA: 0x476A690
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25630
{

	// Fields
	public static readonly UIModelClanWarChampionship.<>c <>9; // 0x0
	public static Comparison<GuildWarTournamentDesc> <>9__72_0; // 0x8
	public static Comparison<TournamentMemberInfo> <>9__101_0; // 0x10

	// Methods

	// RVA: 0x476A698 Offset: 0x476A698 VA: 0x476A698
	private static void .cctor() { }

	// RVA: 0x476A6FC Offset: 0x476A6FC VA: 0x476A6FC
	public void .ctor() { }

	// RVA: 0x476A704 Offset: 0x476A704 VA: 0x476A704
	internal int <InitGuildWarTournamentOpenInfo>b__72_0(GuildWarTournamentDesc x, GuildWarTournamentDesc y) { }

	// RVA: 0x476A730 Offset: 0x476A730 VA: 0x476A730
	internal int <IndividualTop3_ProcessMemberInfo>b__101_0(TournamentMemberInfo x, TournamentMemberInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 25631
{

	// Fields
	public UIModelClanWarChampionship <>4__this; // 0x10
	public bool needPreviousHistory; // 0x18

	// Methods

	// RVA: 0x4765F84 Offset: 0x4765F84 VA: 0x4765F84
	public void .ctor() { }

	// RVA: 0x476A788 Offset: 0x476A788 VA: 0x476A788
	internal void <CheckClanWarChampionshipSlapNeedProto>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 25632
{

	// Fields
	public UIModelClanWarChampionship <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4766A70 Offset: 0x4766A70 VA: 0x4766A70
	public void .ctor() { }

	// RVA: 0x476AB6C Offset: 0x476AB6C VA: 0x476AB6C
	internal void <RequestClanWarChampionshipEliminatorInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass80_0 // TypeDefIndex: 25633
{

	// Fields
	public UIModelClanWarChampionship <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4766EC0 Offset: 0x4766EC0 VA: 0x4766EC0
	public void .ctor() { }

	// RVA: 0x476AD28 Offset: 0x476AD28 VA: 0x476AD28
	internal void <RequestMatchHistory>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 25634
{

	// Fields
	public UIModelClanWarChampionship <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x47672CC Offset: 0x47672CC VA: 0x47672CC
	public void .ctor() { }

	// RVA: 0x476AE8C Offset: 0x476AE8C VA: 0x476AE8C
	internal void <RequestPreviousRoundMatchHistory>b__0(HttpErrorCode errorCode, object res) { }
}
