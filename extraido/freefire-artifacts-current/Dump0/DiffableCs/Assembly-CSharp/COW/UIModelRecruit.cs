// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRecruit : UIBaseModel // TypeDefIndex: 26905
{

	// Fields
	public NewRecruitFilterInfo NewRecruitFilterInfo; // 0x20
	private NewRecruitReqInfo m_NewRecruitReqInfo; // 0x28
	public GroupRecruitNtf RecruitInfo; // 0x30
	private RecruitVarDesc m_RecruitVarDesc; // 0x38
	private uint m_MaxRecruitTagNum; // 0x40
	private SortedDictionary<uint, NewTeamLabelDesc> m_RecruitTeamLabelDict; // 0x48
	private NewTeamLabelDesc m_DefaultRecruitTeamLabelDesc; // 0x50
	public ulong LastManualRefreshTs; // 0x58
	public ulong LastGetRecruitListTs; // 0x60
	public bool AutoReqRecruitListSuccess; // 0x68
	public bool ManualReqRecruitListSuccess; // 0x69
	public bool AutoReqRoomRecruitListSuccess; // 0x6A
	public bool ManualReqRoomRecruitListSuccess; // 0x6B
	public bool CanClickQuickJoin; // 0x6C
	public bool OpenQuickJoin; // 0x6D
	public bool OpenInTeamQuickJoin; // 0x6E
	public bool NeedNoticeRecruit; // 0x6F
	public bool NeedTopShowSelfRecruitInList; // 0x70
	private uint m_RecruitHangupReportDelayCallID; // 0x74
	private ulong m_RecruitHangupReportGroupId; // 0x78
	private string m_RecruitHangupReportCode; // 0x80
	private ulong m_LastRecruitHangupReportGroupId; // 0x88
	private string m_LastRecruitHangupReportCode; // 0x90
	private long m_AccountRecruitBanExpireTs; // 0x98
	private bool m_PendingNoticeChangeTeamReadyTrigger; // 0xA0
	private bool m_HasNoticeChangeTeamReadyTrigger; // 0xA1
	private bool m_HasLoggedNoticeChangeTeamInCurrentGroup; // 0xA2
	private bool m_HasEnteredCurrentGroupByRecruit; // 0xA3
	private bool m_IsNoticeChangeTeamQuickJoinCD; // 0xA4
	private float m_NoticeChangeTeamQuickJoinEndTime; // 0xA8
	private bool m_IsOpenNewRecruit; // 0xAC
	public uint RecruitManualRefreshCD; // 0xB0
	public uint RecruitAutoRefreshCD; // 0xB4
	public uint RecruitClientFilterCD; // 0xB8
	public List<ulong> LastRefreshGroupIds; // 0xC0
	public List<GroupRecruitTeamInfo> LastShowRecruitTeamInfoList; // 0xC8
	private List<GroupRecruitTeamInfo> m_GroupRecruitTeamInfoList; // 0xD0
	private RecruitRoomInfo m_RecruitRoomInfo; // 0xD8
	private List<RecruitRoomInfo> m_RecruitRoomInfoList; // 0xE0
	private List<ulong> m_LastRefreshRoomIds; // 0xE8
	private List<RecruitRoomInfo> m_LastShowRoomRecruitTeamInfoList; // 0xF0
	private bool m_IsCustomRoomMode; // 0xF8

	// Properties
	public NewRecruitReqInfo NewRecruitReqInfo { get; }
	public List<GroupRecruitTeamInfo> GroupRecruitTeamInfoList { get; set; }
	public RecruitVarDesc RecruitVarDesc { get; }
	public float AFKJudgmentTime { get; }
	public float NoticeChangeTeamWaitTime { get; }
	public float NoticeChangeTeamQuickJoinCDTime { get; }
	public uint MaxRecruitTagNum { get; }
	public bool IsOpenNewRecruit { get; }
	public bool IsNoticeChangeTeamQuickJoinCD { get; }
	public bool HasNoticeChangeTeamReadyTrigger { get; }
	public int NoticeChangeTeamQuickJoinCDSecond { get; }
	public RecruitRoomInfo RecruitRoomInfo { get; set; }
	public List<ulong> LastRefreshRoomIds { get; set; }
	public List<RecruitRoomInfo> RecruitRoomInfoList { get; }
	public List<RecruitRoomInfo> LastShowRoomRecruitTeamInfoList { get; set; }
	public bool IsCustomRoomMode { get; set; }

	// Methods

	// RVA: 0x4C32CB4 Offset: 0x4C32CB4 VA: 0x4C32CB4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C32D14 Offset: 0x4C32D14 VA: 0x4C32D14
	public NewRecruitReqInfo get_NewRecruitReqInfo() { }

	// RVA: 0x4C32D6C Offset: 0x4C32D6C VA: 0x4C32D6C
	public List<GroupRecruitTeamInfo> get_GroupRecruitTeamInfoList() { }

	// RVA: 0x4C32DCC Offset: 0x4C32DCC VA: 0x4C32DCC
	public void set_GroupRecruitTeamInfoList(List<GroupRecruitTeamInfo> value) { }

	// RVA: 0x4C32E3C Offset: 0x4C32E3C VA: 0x4C32E3C
	public RecruitVarDesc get_RecruitVarDesc() { }

	// RVA: 0x4C32E9C Offset: 0x4C32E9C VA: 0x4C32E9C
	public float get_AFKJudgmentTime() { }

	// RVA: 0x4C32F10 Offset: 0x4C32F10 VA: 0x4C32F10
	public float get_NoticeChangeTeamWaitTime() { }

	// RVA: 0x4C32F8C Offset: 0x4C32F8C VA: 0x4C32F8C
	public float get_NoticeChangeTeamQuickJoinCDTime() { }

	// RVA: 0x4C33008 Offset: 0x4C33008 VA: 0x4C33008
	public uint get_MaxRecruitTagNum() { }

	// RVA: 0x4C33068 Offset: 0x4C33068 VA: 0x4C33068
	public bool get_IsOpenNewRecruit() { }

	// RVA: 0x4C330C0 Offset: 0x4C330C0 VA: 0x4C330C0
	public bool get_IsNoticeChangeTeamQuickJoinCD() { }

	// RVA: 0x4C33120 Offset: 0x4C33120 VA: 0x4C33120
	public bool get_HasNoticeChangeTeamReadyTrigger() { }

	// RVA: 0x4C33180 Offset: 0x4C33180 VA: 0x4C33180
	public int get_NoticeChangeTeamQuickJoinCDSecond() { }

	// RVA: 0x4C33250 Offset: 0x4C33250 VA: 0x4C33250 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C33914 Offset: 0x4C33914 VA: 0x4C33914
	public void SetNewRecruitFilterInfo(bool isAllMode, bool openMapBonus, uint gameMode, uint matchMode, uint groupMode, uint eventId, uint minRank, uint[] tags) { }

	// RVA: 0x4C33A50 Offset: 0x4C33A50 VA: 0x4C33A50
	public void SetNewRecruitReqInfo(uint minRank, uint maxRank, bool openMapBonus, uint[] groupTags, uint specialModeEventId, bool sendWorld, bool sendGuild, bool sendNewbie = false) { }

	// RVA: 0x4C33B8C Offset: 0x4C33B8C VA: 0x4C33B8C
	public bool CanShowNoticeChangeTeam(bool checkQuickJoinClick = true) { }

	// RVA: 0x4C33F24 Offset: 0x4C33F24 VA: 0x4C33F24
	public bool RefreshNoticeChangeTeamReadyTrigger(bool readyChanged, bool ready, bool isGroupLeader) { }

	// RVA: 0x4C340B0 Offset: 0x4C340B0 VA: 0x4C340B0
	public bool CanStartNoticeChangeTeamReadyTrigger() { }

	// RVA: 0x4C34134 Offset: 0x4C34134 VA: 0x4C34134
	public void MarkNoticeChangeTeamFirstTriggerShown() { }

	// RVA: 0x4C336F4 Offset: 0x4C336F4 VA: 0x4C336F4
	public void ResetNoticeChangeTeamReadyTrigger() { }

	// RVA: 0x4C341E8 Offset: 0x4C341E8 VA: 0x4C341E8
	public bool TryMarkNoticeChangeTeamRecruitGroup() { }

	// RVA: 0x4C3378C Offset: 0x4C3378C VA: 0x4C3378C
	public void ResetNoticeChangeTeamRecruitGroup() { }

	// RVA: 0x4C34058 Offset: 0x4C34058 VA: 0x4C34058
	private void ResetNoticeChangeTeamDisplayTrigger() { }

	// RVA: 0x4C342EC Offset: 0x4C342EC VA: 0x4C342EC
	public void StartNoticeChangeTeamQuickJoinCD() { }

	// RVA: 0x4C337E4 Offset: 0x4C337E4 VA: 0x4C337E4
	public void StopNoticeChangeTeamQuickJoinCD(bool resetQuickJoin) { }

	// RVA: 0x4C33EC0 Offset: 0x4C33EC0 VA: 0x4C33EC0
	private bool IsNoticeChangeTeamQuickJoinChannelWhitelisted() { }

	// RVA: 0x4C343C4 Offset: 0x4C343C4 VA: 0x4C343C4
	private bool IsRecruitChannelWhitelisted(EGroup.InviteChannelType channelType) { }

	// RVA: 0x4C34488 Offset: 0x4C34488 VA: 0x4C34488
	public void RefreshRecruitHangupReportState() { }

	// RVA: 0x4C3470C Offset: 0x4C3470C VA: 0x4C3470C
	private bool CanReportRecruitHangup(out ulong groupId, out string recruitCode) { }

	// RVA: 0x4C34A1C Offset: 0x4C34A1C VA: 0x4C34A1C
	private void RequestRecruitHangupReport(ulong groupId, string recruitCode) { }

	// RVA: 0x4C3493C Offset: 0x4C3493C VA: 0x4C3493C
	private void CancelRecruitHangupReportDelay() { }

	// RVA: 0x4C34B40 Offset: 0x4C34B40 VA: 0x4C34B40
	public void ProcessAccountRecruitBannedNtf(AccountRecruitBannedNtf ntf) { }

	// RVA: 0x4C34DD8 Offset: 0x4C34DD8 VA: 0x4C34DD8
	public bool CheckAccountRecruitBanAndShowTips() { }

	// RVA: 0x4C34E44 Offset: 0x4C34E44 VA: 0x4C34E44
	private bool IsAccountRecruitBanned() { }

	// RVA: 0x4C34C2C Offset: 0x4C34C2C VA: 0x4C34C2C
	private void ShowAccountRecruitBannedTips() { }

	// RVA: 0x4C34F10 Offset: 0x4C34F10 VA: 0x4C34F10
	private int GetAccountRecruitBanRemainingMinutes() { }

	// RVA: 0x4C35054 Offset: 0x4C35054 VA: 0x4C35054
	public void ProcessRecruitReqInfoData(uint gameMode, uint matchMode) { }

	// RVA: 0x4C356E8 Offset: 0x4C356E8 VA: 0x4C356E8
	public void ProcessRecruitListData(List<GroupRecruitTeamInfo> recruitTeamInfos, EGroup.RecruitListType recruitListType) { }

	// RVA: 0x4C335F4 Offset: 0x4C335F4 VA: 0x4C335F4
	public void ClearNewRecruitData() { }

	// RVA: 0x4C35A98 Offset: 0x4C35A98 VA: 0x4C35A98
	public SortedDictionary<uint, NewTeamLabelDesc> GetRecruitTeamLabelDict() { }

	// RVA: 0x4C35AF8 Offset: 0x4C35AF8 VA: 0x4C35AF8
	public NewTeamLabelDesc GetDefaultRecruitTeamLabelDesc() { }

	// RVA: 0x4C35B58 Offset: 0x4C35B58 VA: 0x4C35B58
	public NewTeamLabelDesc GetTeamLabelDescById(uint labelId) { }

	// RVA: 0x4C35C1C Offset: 0x4C35C1C VA: 0x4C35C1C
	public void ProcessRecruitVarDesc(RecruitVarDesc recruitVarDesc) { }

	// RVA: 0x4C35DA8 Offset: 0x4C35DA8 VA: 0x4C35DA8
	public void ProcessRecruitTeamLabelDesc(List<NewTeamLabelDesc> labelDescs) { }

	// RVA: 0x4C35F14 Offset: 0x4C35F14 VA: 0x4C35F14
	public void RequestRecruit(ulong groupId, uint minRank, uint maxRank, uint[] groupTags, bool mapBonus = false, uint specialEventId = 0, bool sendWorld = false, bool sendGuild = false, UIModelRecruit.ERecruitSource source = 1, bool sendNewbie = false) { }

	// RVA: 0x4C363BC Offset: 0x4C363BC VA: 0x4C363BC
	public void RequestGetRecruitInfo(ulong groupId) { }

	// RVA: 0x4C364A0 Offset: 0x4C364A0 VA: 0x4C364A0
	public void RequestStopRecruit(ulong groupId) { }

	// RVA: 0x4C365A8 Offset: 0x4C365A8 VA: 0x4C365A8
	public RecruitPlayerBasicInfo GetRecruitPlayerBasicInfo() { }

	// RVA: 0x4C366C8 Offset: 0x4C366C8 VA: 0x4C366C8
	public void RequestGetRecruitList(EGroup.RecruitListType type, bool openMapBonus, EMatch.GameMode gameMode, EMatch.MatchMode matchMode, EMatch.GroupMode groupMode, uint brRank, uint csRank, uint csPeakRank, uint minRank, uint specialModeEventId, bool isAllMode, ulong[] groupIds) { }

	// RVA: 0x4C369B4 Offset: 0x4C369B4 VA: 0x4C369B4
	public void RequestQuickJoin(ulong groupId, bool openMapBonus, EMatch.GameMode gameMode, EMatch.MatchMode matchMode, EMatch.GroupMode groupMode, uint brRank, uint csRank, uint csPeakRank, uint[] teamTags, uint specialEventModeId, bool isAllMode, EGroup.InviteChannelType channelType = 5) { }

	// RVA: 0x4C36180 Offset: 0x4C36180 VA: 0x4C36180
	public uint[] GetOccupationIdsByRecuritTagId(uint[] tags) { }

	// RVA: 0x4C3710C Offset: 0x4C3710C VA: 0x4C3710C
	public uint GetOccupationIdByRecuritTagId(uint tag) { }

	// RVA: 0x4C371DC Offset: 0x4C371DC VA: 0x4C371DC
	public void DebugLog(string msg) { }

	// RVA: 0x4C37240 Offset: 0x4C37240 VA: 0x4C37240
	public void TryShowRecruitView() { }

	// RVA: 0x4C37B9C Offset: 0x4C37B9C VA: 0x4C37B9C
	public RecruitRoomInfo get_RecruitRoomInfo() { }

	// RVA: 0x4C37BF4 Offset: 0x4C37BF4 VA: 0x4C37BF4
	public void set_RecruitRoomInfo(RecruitRoomInfo value) { }

	// RVA: 0x4C37C5C Offset: 0x4C37C5C VA: 0x4C37C5C
	public List<ulong> get_LastRefreshRoomIds() { }

	// RVA: 0x4C37CBC Offset: 0x4C37CBC VA: 0x4C37CBC
	public void set_LastRefreshRoomIds(List<ulong> value) { }

	// RVA: 0x4C37D2C Offset: 0x4C37D2C VA: 0x4C37D2C
	public List<RecruitRoomInfo> get_RecruitRoomInfoList() { }

	// RVA: 0x4C338B4 Offset: 0x4C338B4 VA: 0x4C338B4
	public List<RecruitRoomInfo> get_LastShowRoomRecruitTeamInfoList() { }

	// RVA: 0x4C37D8C Offset: 0x4C37D8C VA: 0x4C37D8C
	public void set_LastShowRoomRecruitTeamInfoList(List<RecruitRoomInfo> value) { }

	// RVA: 0x4C37DFC Offset: 0x4C37DFC VA: 0x4C37DFC
	public bool get_IsCustomRoomMode() { }

	// RVA: 0x4C37E5C Offset: 0x4C37E5C VA: 0x4C37E5C
	public void set_IsCustomRoomMode(bool value) { }

	// RVA: 0x4C37EC4 Offset: 0x4C37EC4 VA: 0x4C37EC4
	public void RequestRoomRecruit(ulong roomId, ERoom.Type roomType, bool sendWorld, bool sendGuild) { }

	// RVA: 0x4C37FE0 Offset: 0x4C37FE0 VA: 0x4C37FE0
	public void RequestRoomRecruitList(ERoom.Type roomType, uint level, ulong[] roomIdList, ERoom.RecruitListType listType = 0, bool isAllMode = false) { }

	// RVA: 0x4C38120 Offset: 0x4C38120 VA: 0x4C38120
	public void RequestStopRoomRecruitReq(ulong roomId, ERoom.Type roomType) { }

	// RVA: 0x4C38274 Offset: 0x4C38274 VA: 0x4C38274
	public void RequestRoomRecruitReqInfo(ulong roomId, ERoom.Type roomType) { }

	// RVA: 0x4C3836C Offset: 0x4C3836C VA: 0x4C3836C
	public void ProcessRoomRecruitListData(List<RecruitRoomInfo> rooms, ERoom.RecruitListType recruitListType) { }

	// RVA: 0x4C33854 Offset: 0x4C33854 VA: 0x4C33854
	public void ClearRoomRecruitData() { }

	// RVA: 0x4C384A8 Offset: 0x4C384A8 VA: 0x4C384A8
	public void JoinRoomRecruiSecondConfirm(Action success, Action cancel, string recruitNickName, ulong otherAccountId = 0) { }

	// RVA: 0x4C38A14 Offset: 0x4C38A14 VA: 0x4C38A14
	public void .ctor() { }

	// RVA: 0x4C38C30 Offset: 0x4C38C30 VA: 0x4C38C30
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERecruitSource // TypeDefIndex: 26900
{

	// Fields
	public int value__; // 0x0
	public const UIModelRecruit.ERecruitSource Update = 0;
	public const UIModelRecruit.ERecruitSource RecruitEntrance = 1;
	public const UIModelRecruit.ERecruitSource BannedTrioRank = 2;
	public const UIModelRecruit.ERecruitSource NewbieOneKeyRecruit = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26901
{

	// Fields
	public static readonly UIModelRecruit.<>c <>9; // 0x0
	public static Comparison<GroupRecruitTeamInfo> <>9__87_0; // 0x8
	public static Predicate<GroupRecruitTeamInfo> <>9__87_1; // 0x10

	// Methods

	// RVA: 0x4C38C38 Offset: 0x4C38C38 VA: 0x4C38C38
	private static void .cctor() { }

	// RVA: 0x4C38C9C Offset: 0x4C38C9C VA: 0x4C38C9C
	public void .ctor() { }

	// RVA: 0x4C38CA4 Offset: 0x4C38CA4 VA: 0x4C38CA4
	internal int <ProcessRecruitListData>b__87_0(GroupRecruitTeamInfo info, GroupRecruitTeamInfo teamInfo) { }

	// RVA: 0x4C38CCC Offset: 0x4C38CCC VA: 0x4C38CCC
	internal bool <ProcessRecruitListData>b__87_1(GroupRecruitTeamInfo teamInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 26902
{

	// Fields
	public Action success; // 0x10
	public Action cancel; // 0x18

	// Methods

	// RVA: 0x4C38A0C Offset: 0x4C38A0C VA: 0x4C38A0C
	public void .ctor() { }

	// RVA: 0x4C38D5C Offset: 0x4C38D5C VA: 0x4C38D5C
	internal void <JoinRoomRecruiSecondConfirm>b__0() { }

	// RVA: 0x4C38D78 Offset: 0x4C38D78 VA: 0x4C38D78
	internal void <JoinRoomRecruiSecondConfirm>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 26903
{

	// Fields
	public UIModelGroup modelGroup; // 0x10

	// Methods

	// RVA: 0x4C33EB8 Offset: 0x4C33EB8 VA: 0x4C33EB8
	public void .ctor() { }

	// RVA: 0x4C38D94 Offset: 0x4C38D94 VA: 0x4C38D94
	internal bool <CanShowNoticeChangeTeam>b__0(GroupMemberInfo member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 26904
{

	// Fields
	public UIModelRecruit <>4__this; // 0x10
	public ulong groupId; // 0x18
	public string recruitCode; // 0x20

	// Methods

	// RVA: 0x4C34704 Offset: 0x4C34704 VA: 0x4C34704
	public void .ctor() { }

	// RVA: 0x4C38DCC Offset: 0x4C38DCC VA: 0x4C38DCC
	internal void <RefreshRecruitHangupReportState>b__0() { }
}
