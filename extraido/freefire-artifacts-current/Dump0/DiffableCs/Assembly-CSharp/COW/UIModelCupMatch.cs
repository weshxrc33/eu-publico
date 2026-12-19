// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCupMatch : UIBaseModel, OnlineMatch // TypeDefIndex: 25829
{

	// Fields
	private const uint NameOverwriteType_TrialMatchName = 1;
	private const uint NameOverwriteType_ModeName = 2;
	private const uint NameOverwriteType_SeasonName = 3;
	private const uint NameOverwriteType_TimeContent = 4;
	private readonly Dictionary<int, UIModelCupMatch.StateViewInfo> m_StateViewInfoDict; // 0x20
	private Dictionary<int, CupTeamInfo> m_SelfTeamInfoDict; // 0x28
	private Dictionary<int, ulong> m_SelfTeamIDDict; // 0x30
	private Dictionary<int, List<UIModelCupMatch.AccountInfoBasicWithCupInfo>> m_SelfTeamMemberInfoDict; // 0x38
	private Dictionary<int, List<UIModelCupMatch.AccountInfoBasicWithCupInfo>> m_TeamApplicantDict; // 0x40
	private Dictionary<int, List<UIModelCupMatch.AccountInfoBasicWithCupInfo>> m_TeamInvitationDict; // 0x48
	private Dictionary<int, CSAccountCupInfoRes> m_SelfCupInfoDict; // 0x50
	private Dictionary<int, List<ulong>> m_TeamInvitedIdDict; // 0x58
	private Dictionary<ulong, Dictionary<ulong, PresenceInfo>> m_MemberPresenceCache; // 0x60
	private Dictionary<int, ulong> m_TeamInfoEditCoolDownTimeDict; // 0x68
	private Dictionary<int, CSGetCupConfigRes> m_CupConfigDict; // 0x70
	private Dictionary<uint, CupRuleDesc> m_CupRuleDict; // 0x78
	private CupTeamDesc m_CupTeamDesc; // 0x80
	private Dictionary<int, List<ulong>> m_RequestedJoinTeamIDDict; // 0x88
	private Dictionary<int, List<CSAccountCupInfoRes>> m_CacheAccountCupInfo; // 0x90
	private List<int> m_requestQueue; // 0x98
	private const string m_PrefTeamInfoEditCD = "CupMatchTeamInfoEditCD";
	public const string NEWSEASONANOTICE = "CupMatchNewSeasonNotice";
	[CompilerGenerated]
	private bool <TeamMemberInitialized>k__BackingField; // 0xA0
	private float m_LastRequestUseTicketTime; // 0xA4
	private bool m_IsMatchResultNotified; // 0xA8
	private const string CUPMATCHKEY = "CupMatchKey_{0}_{1}";
	private bool m_IsInvalidMatch; // 0xA9
	public bool MatchRecordUpdate; // 0xAA
	public uint OppoTeamIcon; // 0xAC
	public string OppoTeamName; // 0xB0
	private bool m_NeedRequestApplicationList; // 0xB8
	private bool m_NeedRequestInvitationList; // 0xB9
	[CompilerGenerated]
	private ulong <ApplicationListRequestCDEndTime>k__BackingField; // 0xC0
	[CompilerGenerated]
	private ulong <InvitationListRequestCDEndTime>k__BackingField; // 0xC8
	[CompilerGenerated]
	private ulong <FriendCupTeamInfoRequestCDEndTime>k__BackingField; // 0xD0
	public const uint PropID_CreateTeam = 2;
	public const uint PropID_TeamInfoUpdate = 4;
	public const uint PropID_TeamMembersUpdate = 8;
	public const uint PropID_QuitTeam = 16;
	public const uint PropID_TeamApplicantsUpdate = 32;
	public const uint PropID_DismissTeam = 64;
	public const uint PropID_DismissTeamNotify = 128;
	public const uint PropID_RemoveNotify = 256;
	public const uint PropID_Invite = 512;
	public const uint PropID_TeamInvitationUpdate = 1024;
	public const uint PropID_ApproveTeamInvitation = 2048;
	public const uint PropID_JoinTeam = 4096;
	public const uint PropID_MemberPresenceUpdate = 8192;
	public const uint PropID_ConfirmAddNotify = 16384;
	public const uint PropID_ModifyTeamInfo = 32768;
	public const uint PropID_TeamIDChange = 65536;
	public const uint PropID_GetInvitedIdListUpdate = 131072;
	public const uint PropID_UseCupTicket = 262144;
	public const uint PropID_AccountCupInfoBundleNotify = 524288;
	public const uint PropID_ClaimReward = 1048576;
	public const uint PropID_TeamTabRedTipsUpdate = 2097152;
	public const uint PropID_TeamApplicationRedTipsUpdate = 4194304;
	public const uint PropID_TeamInvitationRedTipsUpdate = 8388608;
	public const uint PropID_NoTeamRedTipsUpdate = 16777216;
	public const uint PropID_ClaimRewardTipsUpdate = 33554432;
	public const uint PropID_TeamLockNotify = 67108864;
	public const uint PropID_FirstTimeEnterCupUINotify = 134217728;
	private UIModelCupMatch.CupMatchEntranceState m_HighestPriorityState; // 0xD8
	private int m_HighestPriorityKey; // 0xDC
	private bool m_EntranceStateChecked; // 0xE0
	public bool cupMatchInfoReady; // 0xE1
	public bool teamInfoReady; // 0xE2
	public bool mapInfoReady; // 0xE3
	private Dictionary<int, int> m_CupMatchEntranceTrailOpenTipsDict; // 0xE8
	private Dictionary<int, int> m_CupMatchTeamApplicationTipsDict; // 0xF0
	private Dictionary<int, int> m_CupMatchTeamInvitationTipsDict; // 0xF8
	private Dictionary<int, int> m_CupMatchTeamTabTipsDict; // 0x100
	private Dictionary<int, int> m_CupMatchNoTeamTipsDict; // 0x108
	private Dictionary<int, int> m_CupMatchTeamNotFullTipsDict; // 0x110
	private Dictionary<int, int> m_CupMatchClaimRewardTipsDict; // 0x118

	// Properties
	public bool TeamMemberInitialized { get; set; }
	public bool IsMatchResultNotified { get; set; }
	public bool IsInvalidMatch { get; set; }
	public bool NeedRequestApplicationList { get; set; }
	public bool NeedRequestInvitationList { get; set; }
	public ulong ApplicationListRequestCDEndTime { get; set; }
	public ulong InvitationListRequestCDEndTime { get; set; }
	public ulong FriendCupTeamInfoRequestCDEndTime { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x47DE0B8 Offset: 0x47DE0B8 VA: 0x47DE0B8
	public bool get_TeamMemberInitialized() { }

	[CompilerGenerated]
	// RVA: 0x47DE0C0 Offset: 0x47DE0C0 VA: 0x47DE0C0
	public void set_TeamMemberInitialized(bool value) { }

	// RVA: 0x47DE0C8 Offset: 0x47DE0C8 VA: 0x47DE0C8
	public bool get_IsMatchResultNotified() { }

	// RVA: 0x47DE120 Offset: 0x47DE120 VA: 0x47DE120
	public void set_IsMatchResultNotified(bool value) { }

	// RVA: 0x47DE180 Offset: 0x47DE180 VA: 0x47DE180
	public bool get_IsInvalidMatch() { }

	// RVA: 0x47DE1D8 Offset: 0x47DE1D8 VA: 0x47DE1D8
	public void set_IsInvalidMatch(bool value) { }

	// RVA: 0x47DE238 Offset: 0x47DE238 VA: 0x47DE238
	public bool get_NeedRequestApplicationList() { }

	// RVA: 0x47DE290 Offset: 0x47DE290 VA: 0x47DE290
	public void set_NeedRequestApplicationList(bool value) { }

	// RVA: 0x47DE2F0 Offset: 0x47DE2F0 VA: 0x47DE2F0
	public bool get_NeedRequestInvitationList() { }

	// RVA: 0x47DE348 Offset: 0x47DE348 VA: 0x47DE348
	public void set_NeedRequestInvitationList(bool value) { }

	[CompilerGenerated]
	// RVA: 0x47DE3A8 Offset: 0x47DE3A8 VA: 0x47DE3A8
	public ulong get_ApplicationListRequestCDEndTime() { }

	[CompilerGenerated]
	// RVA: 0x47DE3B0 Offset: 0x47DE3B0 VA: 0x47DE3B0
	public void set_ApplicationListRequestCDEndTime(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x47DE3B8 Offset: 0x47DE3B8 VA: 0x47DE3B8
	public ulong get_InvitationListRequestCDEndTime() { }

	[CompilerGenerated]
	// RVA: 0x47DE3C0 Offset: 0x47DE3C0 VA: 0x47DE3C0
	public void set_InvitationListRequestCDEndTime(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x47DE3C8 Offset: 0x47DE3C8 VA: 0x47DE3C8
	public ulong get_FriendCupTeamInfoRequestCDEndTime() { }

	[CompilerGenerated]
	// RVA: 0x47DE3D0 Offset: 0x47DE3D0 VA: 0x47DE3D0
	public void set_FriendCupTeamInfoRequestCDEndTime(ulong value) { }

	// RVA: 0x47DE3D8 Offset: 0x47DE3D8 VA: 0x47DE3D8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47DE438 Offset: 0x47DE438 VA: 0x47DE438 Slot: 4
	public override void Init() { }

	// RVA: 0x47DE4A4 Offset: 0x47DE4A4 VA: 0x47DE4A4 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x47DE514 Offset: 0x47DE514 VA: 0x47DE514 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x47DE844 Offset: 0x47DE844 VA: 0x47DE844
	public void OnStartMatch() { }

	// RVA: 0x47DE8E0 Offset: 0x47DE8E0 VA: 0x47DE8E0
	public uint GetLevelLowerLimit(int key) { }

	// RVA: 0x47DEA90 Offset: 0x47DEA90 VA: 0x47DEA90
	public uint GetLevelUpperLimit(int key) { }

	// RVA: 0x47DEB20 Offset: 0x47DEB20 VA: 0x47DEB20
	public uint GetLadderScoreLowerLimit(int key) { }

	// RVA: 0x47DEBA8 Offset: 0x47DEBA8 VA: 0x47DEBA8
	public uint GetLadderScoreUpperLimit(int key) { }

	// RVA: 0x47DEC38 Offset: 0x47DEC38 VA: 0x47DEC38
	public bool CheckJoinCreateTimeSatisfy(int key, out string error) { }

	// RVA: 0x47DED78 Offset: 0x47DED78 VA: 0x47DED78
	public bool CheckLevelSatisfy(int key) { }

	// RVA: 0x47DEF64 Offset: 0x47DEF64 VA: 0x47DEF64
	public bool CheckLadderScoreSatisfy(int key) { }

	// RVA: 0x47DF15C Offset: 0x47DF15C VA: 0x47DF15C
	public CupOpenInfoDesc GetCupMatchOpenInfo(int key) { }

	// RVA: 0x47DE970 Offset: 0x47DE970 VA: 0x47DE970
	public CupRuleDesc GetCupRuleInfo(int key) { }

	// RVA: 0x47DF30C Offset: 0x47DF30C VA: 0x47DF30C
	public uint GetMaxTier(int key) { }

	// RVA: 0x47DF52C Offset: 0x47DF52C VA: 0x47DF52C
	public bool HasBlockCupMatch() { }

	// RVA: 0x47DF6F4 Offset: 0x47DF6F4 VA: 0x47DF6F4
	public bool IsInBlackList(int key) { }

	// RVA: 0x47DF784 Offset: 0x47DF784 VA: 0x47DF784
	public CupSettingDesc GetCupMatchSetting(int key) { }

	// RVA: 0x47DF80C Offset: 0x47DF80C VA: 0x47DF80C
	public CupCDNSettingDesc GetCupCDNSetting(int key) { }

	// RVA: 0x47DF894 Offset: 0x47DF894 VA: 0x47DF894
	public CupNameOverwriteDesc GetCupNameOverwriteDesc(int key, uint nameType) { }

	// RVA: 0x47DFB60 Offset: 0x47DFB60 VA: 0x47DFB60
	public List<CupChestDesc> GetCupChestList(int key, uint tier, bool isTicket) { }

	// RVA: 0x47DF1E4 Offset: 0x47DF1E4 VA: 0x47DF1E4
	public CSGetCupConfigRes GetCupConfig(int key) { }

	// RVA: 0x47DFCC8 Offset: 0x47DFCC8 VA: 0x47DFCC8
	public CupChestDesc GetFirstCupMatchRewardDesc(int key, uint tier, bool ticket) { }

	// RVA: 0x47DFDF4 Offset: 0x47DFDF4 VA: 0x47DFDF4
	public CupChestDesc GetCupMatchRewardDescByWins(int key, uint tier, bool ticket, int wins) { }

	// RVA: 0x47DFF58 Offset: 0x47DFF58 VA: 0x47DFF58
	public CupChestDesc GetCupMatchRewardDescByBattleRecord(int key, uint tier, bool ticket) { }

	// RVA: 0x47E032C Offset: 0x47E032C VA: 0x47E032C
	public uint GetTeamScale(int key) { }

	// RVA: 0x47E04B8 Offset: 0x47E04B8 VA: 0x47E04B8
	public void SetPrefsCupKey(int key, bool value) { }

	// RVA: 0x47E0644 Offset: 0x47E0644 VA: 0x47E0644
	public bool IsNotYetEnterredCupMatchExist() { }

	// RVA: 0x47E08B0 Offset: 0x47E08B0 VA: 0x47E08B0
	public bool GetPrefsCupKey(int key) { }

	// RVA: 0x47E0A88 Offset: 0x47E0A88 VA: 0x47E0A88
	public bool IsFirstReward(CupChestDesc cupChest) { }

	// RVA: 0x47E0B90 Offset: 0x47E0B90 VA: 0x47E0B90
	public int GetCupMatchWinsBeforeLose(int key) { }

	// RVA: 0x47E016C Offset: 0x47E016C VA: 0x47E016C
	public int GetCupMatchWins(int key) { }

	// RVA: 0x47E0B38 Offset: 0x47E0B38 VA: 0x47E0B38
	public uint GetMatchTotalNum() { }

	// RVA: 0x47E0D10 Offset: 0x47E0D10 VA: 0x47E0D10
	public string GetCupMatchName(int key, string originNameKey = "") { }

	// RVA: 0x47E0EE4 Offset: 0x47E0EE4 VA: 0x47E0EE4
	public string GetCupMatchModeName(int key) { }

	// RVA: 0x47E1060 Offset: 0x47E1060 VA: 0x47E1060
	public string GetCupMatchSeasonNameWithIDOverwrite(int key) { }

	// RVA: 0x47E1280 Offset: 0x47E1280 VA: 0x47E1280
	public bool IsDisableWeaponSkin(int key) { }

	// RVA: 0x47E1350 Offset: 0x47E1350 VA: 0x47E1350
	public UIModelCupMatch.StateViewInfo GetStateViewInfo(UIModelCupMatch.CupMatchOpenState curState) { }

	// RVA: 0x47E0390 Offset: 0x47E0390 VA: 0x47E0390
	public uint PlayerNumberLimit(int key) { }

	// RVA: 0x47E1448 Offset: 0x47E1448 VA: 0x47E1448
	public bool CupMatchIsOpen(int key) { }

	// RVA: 0x47E1568 Offset: 0x47E1568 VA: 0x47E1568
	public UIModelCupMatch.CupMatchOpenState GetCupMatchOpenState(CupOpenInfoDesc cupOpenInfo) { }

	// RVA: 0x47E1BE8 Offset: 0x47E1BE8 VA: 0x47E1BE8
	public ulong GetMapCloseTime(int key) { }

	// RVA: 0x47E1D44 Offset: 0x47E1D44 VA: 0x47E1D44
	public ulong GetNextOpenTime(CupOpenInfoDesc cupOpenInfo, UIModelCupMatch.CupMatchOpenState cupMatchState) { }

	// RVA: 0x47E18C8 Offset: 0x47E18C8 VA: 0x47E18C8
	private void SetTipsIfDifferentOpenDay(int key, MapOpeningInfo mapInfo) { }

	// RVA: 0x47E1FD0 Offset: 0x47E1FD0 VA: 0x47E1FD0
	public bool CupMatchCanUseTicket(int key) { }

	// RVA: 0x47E214C Offset: 0x47E214C VA: 0x47E214C
	public uint GetCupMatchIDByType(uint type) { }

	// RVA: 0x47E2414 Offset: 0x47E2414 VA: 0x47E2414
	public string GetSeasonStartEndTimeString(CupOpenInfoDesc cupOpenInfo, bool showYear = true) { }

	// RVA: 0x47E0800 Offset: 0x47E0800 VA: 0x47E0800
	public List<int> GetOpenCupMatchList() { }

	// RVA: 0x47E2738 Offset: 0x47E2738 VA: 0x47E2738
	public string GetCupMatchPhaseStringByWins(int key) { }

	// RVA: 0x47E2958 Offset: 0x47E2958 VA: 0x47E2958
	public string GetCupMatchPhaseString(int key) { }

	// RVA: 0x47E2E04 Offset: 0x47E2E04 VA: 0x47E2E04
	public string GetCupMatchChallengePhaseString(int key) { }

	// RVA: 0x47E300C Offset: 0x47E300C VA: 0x47E300C
	public bool HasLoseMatch(int key) { }

	// RVA: 0x47E32F8 Offset: 0x47E32F8 VA: 0x47E32F8
	public bool HasClaimedReward(int key) { }

	// RVA: 0x47E343C Offset: 0x47E343C VA: 0x47E343C
	public bool CanClaimReward(int key) { }

	// RVA: 0x47E36CC Offset: 0x47E36CC VA: 0x47E36CC
	public bool IsInCanJoinTeamTime(int key) { }

	// RVA: 0x47E3838 Offset: 0x47E3838 VA: 0x47E3838
	public bool SelfHasTeam(int key) { }

	// RVA: 0x47E0C54 Offset: 0x47E0C54 VA: 0x47E0C54
	public CupTeamInfo GetSelfTeamInfo(int key) { }

	// RVA: 0x47E38A8 Offset: 0x47E38A8 VA: 0x47E38A8
	public ulong GetSelfTeamID(int key) { }

	// RVA: 0x47E3964 Offset: 0x47E3964 VA: 0x47E3964
	public bool SelfIsCaptain(int key) { }

	// RVA: 0x47E3A50 Offset: 0x47E3A50 VA: 0x47E3A50
	public List<ulong> GetRequestedTeamIDList(int key) { }

	// RVA: 0x47E3B0C Offset: 0x47E3B0C VA: 0x47E3B0C
	public void ClearRequestedTeamIDList(int key) { }

	// RVA: 0x47E3BE4 Offset: 0x47E3BE4 VA: 0x47E3BE4
	public List<CSAccountCupInfoRes> GetCacheAccountCupInfoList(int key) { }

	// RVA: 0x47E3CA0 Offset: 0x47E3CA0 VA: 0x47E3CA0
	public List<UIModelCupMatch.AccountInfoBasicWithCupInfo> GetSelfTeamMembers(int key, bool includeSelf = true) { }

	// RVA: 0x47E3E50 Offset: 0x47E3E50 VA: 0x47E3E50
	public bool IsFriendInTeam(int key, FriendAccountInfo friendInfo) { }

	// RVA: 0x47E4094 Offset: 0x47E4094 VA: 0x47E4094
	public EPresence.AccountPresence TeamMemberPresence(ulong id, ulong teamID) { }

	// RVA: 0x47E4198 Offset: 0x47E4198 VA: 0x47E4198
	public EPresence.SocialPresence TeamMemberSocialPresence(ulong id, ulong teamID) { }

	// RVA: 0x47E429C Offset: 0x47E429C VA: 0x47E429C
	public ulong TeamMemberGroupID(ulong id, ulong teamID) { }

	// RVA: 0x47E43C0 Offset: 0x47E43C0 VA: 0x47E43C0
	public string TeamMemberPresenceString(ulong id, ulong teamID) { }

	// RVA: 0x47E46F8 Offset: 0x47E46F8 VA: 0x47E46F8
	public List<UIModelCupMatch.AccountInfoBasicWithCupInfo> GetTeamApplicants(int key) { }

	// RVA: 0x47E47B4 Offset: 0x47E47B4 VA: 0x47E47B4
	public List<UIModelCupMatch.AccountInfoBasicWithCupInfo> GetTeamInvitations(int key) { }

	// RVA: 0x47E4870 Offset: 0x47E4870 VA: 0x47E4870
	public uint GetSelfMembersNum(int key) { }

	// RVA: 0x47E4940 Offset: 0x47E4940 VA: 0x47E4940
	public void UpdateTeamInfoEditCD(int key) { }

	// RVA: 0x47E4AF8 Offset: 0x47E4AF8 VA: 0x47E4AF8
	public ulong GetTeamInfoEditCD(int key) { }

	// RVA: 0x47E4BB4 Offset: 0x47E4BB4 VA: 0x47E4BB4
	private void UpdateTeamID(int key, ulong teamID) { }

	// RVA: 0x47E5030 Offset: 0x47E5030 VA: 0x47E5030
	public void SortTeamMember(List<UIModelCupMatch.AccountInfoBasicWithCupInfo> members, bool sortPresence, CupTeamInfo teamInfo) { }

	// RVA: 0x47E2B5C Offset: 0x47E2B5C VA: 0x47E2B5C
	public uint GetRemainMatchTimes(int key) { }

	// RVA: 0x47E5194 Offset: 0x47E5194 VA: 0x47E5194
	public bool IsFinishAllGame(int key) { }

	// RVA: 0x47E5204 Offset: 0x47E5204 VA: 0x47E5204
	public bool HasNonTeamMemberPlayerInGroup(int key, List<GroupMemberInfo> members) { }

	// RVA: 0x47E5490 Offset: 0x47E5490 VA: 0x47E5490
	public bool UsedTicket(int key) { }

	// RVA: 0x47E3380 Offset: 0x47E3380 VA: 0x47E3380
	public CSAccountCupInfoRes GetSelfCupInfo(int key) { }

	// RVA: 0x47E5518 Offset: 0x47E5518 VA: 0x47E5518
	public bool IsTeamLocked(int key) { }

	// RVA: 0x47E55A0 Offset: 0x47E55A0 VA: 0x47E55A0
	public CupTeamInfo GetTeamInfoByTeamID(ulong teamID) { }

	// RVA: 0x47E30B4 Offset: 0x47E30B4 VA: 0x47E30B4
	public List<int> GetHistoryResult(int key) { }

	// RVA: 0x47E2CB0 Offset: 0x47E2CB0 VA: 0x47E2CB0
	public bool IsCupMatchChampion(int key) { }

	// RVA: 0x47E579C Offset: 0x47E579C VA: 0x47E579C
	public bool IsFirstLoseMatch(int key) { }

	// RVA: 0x47E5850 Offset: 0x47E5850 VA: 0x47E5850
	public UIModelCupMatch.CupMatchResult GetLastMatchResult(int key) { }

	// RVA: 0x47E58F0 Offset: 0x47E58F0 VA: 0x47E58F0
	public int GetSelfMatchIndexByMatchCnt(int matchCnt) { }

	// RVA: 0x47E5968 Offset: 0x47E5968 VA: 0x47E5968
	public bool IsSelfTeamBattleIndex(int index) { }

	// RVA: 0x47E59D8 Offset: 0x47E59D8 VA: 0x47E59D8
	public uint GetSelfTeamTier(int key) { }

	// RVA: 0x47E363C Offset: 0x47E363C VA: 0x47E363C
	public bool HasPlayedOneGame(int key) { }

	// RVA: 0x47E5A58 Offset: 0x47E5A58 VA: 0x47E5A58
	public bool IsInvitedAccount(int key, FriendAccountInfo accountInfo) { }

	// RVA: 0x47E5B1C Offset: 0x47E5B1C VA: 0x47E5B1C
	public List<ulong> GetInvitedIdList(int key) { }

	// RVA: 0x47E1864 Offset: 0x47E1864 VA: 0x47E1864
	public static int GenerateKey(uint type, uint id) { }

	// RVA: 0x47DF2A0 Offset: 0x47DF2A0 VA: 0x47DF2A0
	public static uint GetCupMatchTypeByKey(int key) { }

	// RVA: 0x47E23A0 Offset: 0x47E23A0 VA: 0x47E23A0
	public static uint GetCupMatchIDByKey(int key) { }

	// RVA: 0x47E5BD8 Offset: 0x47E5BD8 VA: 0x47E5BD8 Slot: 16
	public bool AllProtocalReady() { }

	// RVA: 0x47E5C60 Offset: 0x47E5C60 VA: 0x47E5C60 Slot: 17
	public bool SetEntranceBtnState() { }

	// RVA: 0x47E5FE8 Offset: 0x47E5FE8 VA: 0x47E5FE8 Slot: 14
	public OnlineMatchEntranceState GetEntranceBtnState() { }

	// RVA: 0x47E6058 Offset: 0x47E6058 VA: 0x47E6058
	public int GetHightestPriorityMatchType() { }

	// RVA: 0x47E60C8 Offset: 0x47E60C8 VA: 0x47E60C8 Slot: 15
	public void SetEntranceWarmUpState() { }

	// RVA: 0x47E62E0 Offset: 0x47E62E0 VA: 0x47E62E0 Slot: 20
	public void SetLobbyEntranceWarmUpPlayerPrefs() { }

	// RVA: 0x47E64A0 Offset: 0x47E64A0 VA: 0x47E64A0 Slot: 21
	public void SetLobbyEntranceMatchOpenPlayerPrefs() { }

	// RVA: 0x47E6680 Offset: 0x47E6680 VA: 0x47E6680 Slot: 22
	public DateTime MatchStartTime() { }

	// RVA: 0x47E67E8 Offset: 0x47E67E8 VA: 0x47E67E8
	public static int GetLobbyEntrancePriority() { }

	// RVA: 0x47E6834 Offset: 0x47E6834 VA: 0x47E6834 Slot: 23
	public int LobbyEntrancePriority() { }

	// RVA: 0x47E6894 Offset: 0x47E6894 VA: 0x47E6894 Slot: 18
	public bool CanShowEntranceCountDown() { }

	// RVA: 0x47E6A74 Offset: 0x47E6A74 VA: 0x47E6A74 Slot: 19
	public ulong GetCountDownTime() { }

	// RVA: 0x47E6B30 Offset: 0x47E6B30 VA: 0x47E6B30
	public void SetTeamInfoFlag() { }

	// RVA: 0x47E6C4C Offset: 0x47E6C4C VA: 0x47E6C4C
	public void SetCupMatchInfoFlag() { }

	// RVA: 0x47E6D68 Offset: 0x47E6D68 VA: 0x47E6D68
	public void SetMapInfoFlag() { }

	// RVA: 0x47E6E7C Offset: 0x47E6E7C VA: 0x47E6E7C
	public void SoloConfirm(int key, bool isBlock = false) { }

	// RVA: 0x47E741C Offset: 0x47E741C VA: 0x47E741C
	public void RequestAllCupConfigReq(LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47E7090 Offset: 0x47E7090 VA: 0x47E7090
	public void RequestCreateTeam(uint type, uint id, string name, string countryOrArea, uint clanAvatar, uint clanBanner, uint http_option = 0) { }

	// RVA: 0x47E76CC Offset: 0x47E76CC VA: 0x47E76CC
	public void RequestJoinTeam(int key, ulong friendID, ulong teamID, bool byChat) { }

	// RVA: 0x47E7C88 Offset: 0x47E7C88 VA: 0x47E7C88
	private void CacheRequestedJoinTeamID(int key, ulong teamID) { }

	// RVA: 0x47E7EA8 Offset: 0x47E7EA8 VA: 0x47E7EA8
	public void RequestModifyTeamInfo(int key, string teamName, string countryOrArea, uint clanAvatar, uint clanBanner) { }

	// RVA: 0x47E8178 Offset: 0x47E8178 VA: 0x47E8178
	public void RequestTeamInfoByTeamID(int key, ulong teamID, bool requestTeamApplication = false) { }

	// RVA: 0x47E8498 Offset: 0x47E8498 VA: 0x47E8498
	public void RequestSelfTeamMembers(uint type, uint id) { }

	// RVA: 0x47E8570 Offset: 0x47E8570 VA: 0x47E8570
	public void RequestTeamMembers(int key, ulong teamID, bool requestTeamMemberPresence = false, bool forcePresence = false) { }

	// RVA: 0x47E87F4 Offset: 0x47E87F4 VA: 0x47E87F4
	public void RequestQuitTeam(int key, bool toNewTeam = false, bool requestApproveJoinTeamInvitation = false, ulong inviter = 0, ulong inviterTeam = 0) { }

	// RVA: 0x47E8B34 Offset: 0x47E8B34 VA: 0x47E8B34
	public void RequestDismissTeam(int key, bool toNewTeam = false, bool requestApproveJoinTeamInvitation = false, ulong inviter = 0, ulong inviterTeam = 0) { }

	// RVA: 0x47E8E64 Offset: 0x47E8E64 VA: 0x47E8E64
	public void RequestTeamApplicantList(int key, bool force = false) { }

	// RVA: 0x47E91D0 Offset: 0x47E91D0 VA: 0x47E91D0
	public void RequestInvitationList(uint type, uint id, bool force = false) { }

	// RVA: 0x47E955C Offset: 0x47E955C VA: 0x47E955C
	public void RequestInvitedIdList(int key) { }

	[IDTag(0)]
	// RVA: 0x47E97A4 Offset: 0x47E97A4 VA: 0x47E97A4
	public void RequestApproveApplication(int key, ulong applicantID) { }

	[IDTag(1)]
	// RVA: 0x47E9AC8 Offset: 0x47E9AC8 VA: 0x47E9AC8
	public void RequestApproveApplication(int key, UIModelCupMatch.AccountInfoBasicWithCupInfo basicInfoWithCupTier) { }

	// RVA: 0x47E9E18 Offset: 0x47E9E18 VA: 0x47E9E18
	public void RequestDeclineApplication(int key, ulong[] applicantIDs) { }

	// RVA: 0x47EA14C Offset: 0x47EA14C VA: 0x47EA14C
	public void RequestInvite(int key, ulong inviteeID) { }

	// RVA: 0x47EA568 Offset: 0x47EA568 VA: 0x47EA568
	public void RequestApproveJoinTeamInvitation(int key, ulong inviter, ulong inviterTeam) { }

	// RVA: 0x47EA870 Offset: 0x47EA870 VA: 0x47EA870
	public void RequestDeclineJoinTeamInvitation(int key, ulong[] inviterIDs) { }

	// RVA: 0x47EAC50 Offset: 0x47EAC50 VA: 0x47EAC50
	public void RequestTeamMemberPresence(int key, bool force = false) { }

	// RVA: 0x47EAE90 Offset: 0x47EAE90 VA: 0x47EAE90
	public void RequestRemoveTeamMember(int key, ulong removeeID) { }

	// RVA: 0x47EB19C Offset: 0x47EB19C VA: 0x47EB19C
	public void RequestAccountCupInfoBundleByAccountIDsOrderly(uint type, uint id, ulong[] accountIDs, bool needTeamInfo, bool isSearch = false) { }

	// RVA: 0x47EB414 Offset: 0x47EB414 VA: 0x47EB414
	public void RequestClaimCupReward(uint type, uint id) { }

	// RVA: 0x47EB648 Offset: 0x47EB648 VA: 0x47EB648
	public bool IsInRequestTicketCD() { }

	// RVA: 0x47EB73C Offset: 0x47EB73C VA: 0x47EB73C
	public void RequestUseTicket(uint type, uint id) { }

	// RVA: 0x47EB9C0 Offset: 0x47EB9C0 VA: 0x47EB9C0
	public void RequestVerifyAndLockCupTeam(uint type, uint id) { }

	// RVA: 0x47EBD90 Offset: 0x47EBD90 VA: 0x47EBD90
	public void InitAccountCupInfo(LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47EBFC0 Offset: 0x47EBFC0 VA: 0x47EBFC0
	public void OnJoinApplicantNotify(uint type, uint id) { }

	// RVA: 0x47EC14C Offset: 0x47EC14C VA: 0x47EC14C
	public void OnConfrimAddNotify(ConfirmAddCupTeamReq ntf) { }

	// RVA: 0x47EC2D0 Offset: 0x47EC2D0 VA: 0x47EC2D0
	public void OnDismissNotify(uint type, uint id, ulong teamID) { }

	// RVA: 0x47EC4A0 Offset: 0x47EC4A0 VA: 0x47EC4A0
	public void OnRemoveNotify(uint type, uint id, ulong teamID, ulong removeeID) { }

	// RVA: 0x47EC780 Offset: 0x47EC780 VA: 0x47EC780
	public void OnInviteNotify(uint type, uint id) { }

	// RVA: 0x47ECAF8 Offset: 0x47ECAF8 VA: 0x47ECAF8
	public void OnApproveInviteNotify(uint type, uint id) { }

	// RVA: 0x47ECBE0 Offset: 0x47ECBE0 VA: 0x47ECBE0
	public void OnTeamMemeberPresenceNotify(PresenceListRes presenceData, int cupKey) { }

	// RVA: 0x47ED074 Offset: 0x47ED074 VA: 0x47ED074
	public int GetEntranceTrailOpenTipsCnt(int key) { }

	// RVA: 0x47E1F24 Offset: 0x47E1F24 VA: 0x47E1F24
	public void SetEntranceTrailOpenTipsCnt(int key, int cnt) { }

	// RVA: 0x47EC090 Offset: 0x47EC090 VA: 0x47EC090
	public int GetCupMatchTeamApplicationTipsCnt(int key) { }

	// RVA: 0x47E4E44 Offset: 0x47E4E44 VA: 0x47E4E44
	public void SetCupMatchTeamApplicationTipsCnt(int key, int cnt) { }

	// RVA: 0x47EC850 Offset: 0x47EC850 VA: 0x47EC850
	public int GetCupMatchTeamInvitationTipsCnt(int key) { }

	// RVA: 0x47EC90C Offset: 0x47EC90C VA: 0x47EC90C
	public void SetCupMatchTeamInvitationTipsCnt(int key, int cnt) { }

	// RVA: 0x47ED318 Offset: 0x47ED318 VA: 0x47ED318
	public int GetTeamApplyTipsCnt(int key) { }

	// RVA: 0x47ED3A0 Offset: 0x47ED3A0 VA: 0x47ED3A0
	public int GetAllLobbyTipsCnt() { }

	// RVA: 0x47ED71C Offset: 0x47ED71C VA: 0x47ED71C
	public int GetCupMatchTeamTabTipsCnt(int key) { }

	// RVA: 0x47ED130 Offset: 0x47ED130 VA: 0x47ED130
	public void UpdateCupMatchTeamTabTipsCnt(int key) { }

	// RVA: 0x47ED7D8 Offset: 0x47ED7D8 VA: 0x47ED7D8
	public void SetClaimRewardTipsCnt(int key, int cnt) { }

	// RVA: 0x47ED660 Offset: 0x47ED660 VA: 0x47ED660
	public int GetClaimRewardTipsCnt(int key) { }

	// RVA: 0x47ED9B8 Offset: 0x47ED9B8 VA: 0x47ED9B8 Slot: 24
	public List<AdvertDesc> GetEntranceCdnDesc() { }

	// RVA: 0x47EDAAC Offset: 0x47EDAAC VA: 0x47EDAAC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x47EE3E4 Offset: 0x47EE3E4 VA: 0x47EE3E4
	private bool <GetFirstCupMatchRewardDesc>b__137_0(CupChestDesc r) { }

	[CompilerGenerated]
	// RVA: 0x47EE3E8 Offset: 0x47EE3E8 VA: 0x47EE3E8
	private void <RequestAllCupConfigReq>b__226_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47EE8D4 Offset: 0x47EE8D4 VA: 0x47EE8D4
	private void <InitAccountCupInfo>b__252_0(HttpErrorCode errorcode, object res) { }

	// RVA: 0x47EEBB0 Offset: 0x47EEBB0 VA: 0x47EEBB0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x47EEBB8 Offset: 0x47EEBB8 VA: 0x47EEBB8
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x47EEBC0 Offset: 0x47EEBC0 VA: 0x47EEBC0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MemberType // TypeDefIndex: 25784
{

	// Fields
	public int value__; // 0x0
	public const UIModelCupMatch.MemberType Normal = 1;
	public const UIModelCupMatch.MemberType Captain = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CupMatchCDNBgType // TypeDefIndex: 25785
{

	// Fields
	public int value__; // 0x0
	public const UIModelCupMatch.CupMatchCDNBgType Cup01 = 1;
	public const UIModelCupMatch.CupMatchCDNBgType Cup02 = 2;
	public const UIModelCupMatch.CupMatchCDNBgType Cup03 = 3;
	public const UIModelCupMatch.CupMatchCDNBgType Cup05 = 4;
	public const UIModelCupMatch.CupMatchCDNBgType Cup06 = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgs // TypeDefIndex: 25786
{

	// Fields
	public bool success; // 0x10
	public int key; // 0x14
	public bool needCheckKey; // 0x18

	// Methods

	// RVA: 0x47EEBC8 Offset: 0x47EEBC8 VA: 0x47EEBC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsRemove : UIModelCupMatch.NotifyArgs // TypeDefIndex: 25787
{

	// Fields
	public bool removeSelf; // 0x19

	// Methods

	// RVA: 0x47EEBD8 Offset: 0x47EEBD8 VA: 0x47EEBD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsJoin : UIModelCupMatch.NotifyArgs // TypeDefIndex: 25788
{

	// Fields
	public ulong friendID; // 0x20
	public bool teamIsFull; // 0x28
	public bool sameTeamRequest; // 0x29

	// Methods

	// RVA: 0x47EEBE8 Offset: 0x47EEBE8 VA: 0x47EEBE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsInvite : UIModelCupMatch.NotifyArgs // TypeDefIndex: 25789
{

	// Fields
	public ulong invitee; // 0x20
	public bool sameRequest; // 0x28

	// Methods

	// RVA: 0x47EEBF8 Offset: 0x47EEBF8 VA: 0x47EEBF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsQuit : UIModelCupMatch.NotifyArgs // TypeDefIndex: 25790
{

	// Fields
	public bool toNewTeam; // 0x19

	// Methods

	// RVA: 0x47EEC08 Offset: 0x47EEC08 VA: 0x47EEC08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsDismiss : UIModelCupMatch.NotifyArgs // TypeDefIndex: 25791
{

	// Fields
	public bool toNewTeam; // 0x19

	// Methods

	// RVA: 0x47EEC18 Offset: 0x47EEC18 VA: 0x47EEC18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsTeamInfo : UIModelCupMatch.NotifyArgs // TypeDefIndex: 25792
{

	// Fields
	public CupTeamInfo teamInfo; // 0x20

	// Methods

	// RVA: 0x47EEC28 Offset: 0x47EEC28 VA: 0x47EEC28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsTeamMemberInfo : UIModelCupMatch.NotifyArgs // TypeDefIndex: 25793
{

	// Fields
	public List<UIModelCupMatch.AccountInfoBasicWithCupInfo> teamMemberInfo; // 0x20
	public bool requestedPresence; // 0x28

	// Methods

	// RVA: 0x47EEC38 Offset: 0x47EEC38 VA: 0x47EEC38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsAccountCupInfoBundle : UIModelCupMatch.NotifyArgs // TypeDefIndex: 25794
{

	// Fields
	public bool isSearch; // 0x19

	// Methods

	// RVA: 0x47EEC48 Offset: 0x47EEC48 VA: 0x47EEC48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StateViewInfo // TypeDefIndex: 25795
{

	// Fields
	public string stateText; // 0x10
	public string stateDescText; // 0x18

	// Methods

	// RVA: 0x47EEC58 Offset: 0x47EEC58 VA: 0x47EEC58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CupMatchOpenState // TypeDefIndex: 25796
{

	// Fields
	public int value__; // 0x0
	public const UIModelCupMatch.CupMatchOpenState UnOpen = 0;
	public const UIModelCupMatch.CupMatchOpenState EntranceOpen = 1;
	public const UIModelCupMatch.CupMatchOpenState SeasonOpen = 2;
	public const UIModelCupMatch.CupMatchOpenState TodayOpen = 3;
	public const UIModelCupMatch.CupMatchOpenState TodayUnOpen = 4;
	public const UIModelCupMatch.CupMatchOpenState Result = 5;
	public const UIModelCupMatch.CupMatchOpenState MatchClose = 6;
	public const UIModelCupMatch.CupMatchOpenState SeasonClose = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CupMatchResult // TypeDefIndex: 25797
{

	// Fields
	public int value__; // 0x0
	public const UIModelCupMatch.CupMatchResult Win = 0;
	public const UIModelCupMatch.CupMatchResult Lose = 1;
	public const UIModelCupMatch.CupMatchResult UnKnow = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CupMatchEntranceState // TypeDefIndex: 25798
{

	// Fields
	public int value__; // 0x0
	public const UIModelCupMatch.CupMatchEntranceState Closed = 0;
	public const UIModelCupMatch.CupMatchEntranceState Paused = 1;
	public const UIModelCupMatch.CupMatchEntranceState WarmUp = 2;
	public const UIModelCupMatch.CupMatchEntranceState Opened = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AccountInfoBasicWithCupInfo // TypeDefIndex: 25799
{

	// Fields
	public AccountInfoBasic AccountInfoBasic; // 0x10
	public uint Tier; // 0x18
	public ulong TeamID; // 0x20
	public bool UseTicket; // 0x28
	public uint MemberType; // 0x2C

	// Methods

	// RVA: 0x47EEC60 Offset: 0x47EEC60 VA: 0x47EEC60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25800
{

	// Fields
	public static readonly UIModelCupMatch.<>c <>9; // 0x0
	public static Converter<UIModelCupMatch.AccountInfoBasicWithCupInfo, ulong> <>9__245_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__248_1; // 0x10
	public static Predicate<UIModelCupMatch.AccountInfoBasicWithCupInfo> <>9__250_1; // 0x18
	public static Converter<UIModelCupMatch.AccountInfoBasicWithCupInfo, ulong> <>9__251_0; // 0x20

	// Methods

	// RVA: 0x47EEC68 Offset: 0x47EEC68 VA: 0x47EEC68
	private static void .cctor() { }

	// RVA: 0x47EECCC Offset: 0x47EECCC VA: 0x47EECCC
	public void .ctor() { }

	// RVA: 0x47EECD4 Offset: 0x47EECD4 VA: 0x47EECD4
	internal ulong <RequestTeamMemberPresence>b__245_0(UIModelCupMatch.AccountInfoBasicWithCupInfo e) { }

	// RVA: 0x47EECF8 Offset: 0x47EECF8 VA: 0x47EECF8
	internal CommonRewardItemInfo <RequestClaimCupReward>b__248_1(BaseItemInfo item) { }

	// RVA: 0x47EED04 Offset: 0x47EED04 VA: 0x47EED04
	internal bool <RequestUseTicket>b__250_1(UIModelCupMatch.AccountInfoBasicWithCupInfo a) { }

	// RVA: 0x47EED94 Offset: 0x47EED94 VA: 0x47EED94
	internal ulong <RequestVerifyAndLockCupTeam>b__251_0(UIModelCupMatch.AccountInfoBasicWithCupInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass135_0 // TypeDefIndex: 25801
{

	// Fields
	public uint tier; // 0x10
	public bool isTicket; // 0x14

	// Methods

	// RVA: 0x47EEDB8 Offset: 0x47EEDB8 VA: 0x47EEDB8
	public void .ctor() { }

	// RVA: 0x47EEDC0 Offset: 0x47EEDC0 VA: 0x47EEDC0
	internal bool <GetCupChestList>b__0(CupChestDesc c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 25802
{

	// Fields
	public int wins; // 0x10

	// Methods

	// RVA: 0x47EEE4C Offset: 0x47EEE4C VA: 0x47EEE4C
	public void .ctor() { }

	// RVA: 0x47EEE54 Offset: 0x47EEE54 VA: 0x47EEE54
	internal bool <GetCupMatchRewardDescByWins>b__0(CupChestDesc r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass177_0 // TypeDefIndex: 25803
{

	// Fields
	public ulong selfAccountID; // 0x10

	// Methods

	// RVA: 0x47EEE78 Offset: 0x47EEE78 VA: 0x47EEE78
	public void .ctor() { }

	// RVA: 0x47EEE80 Offset: 0x47EEE80 VA: 0x47EEE80
	internal bool <GetSelfTeamMembers>b__0(UIModelCupMatch.AccountInfoBasicWithCupInfo m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass189_0 // TypeDefIndex: 25804
{

	// Fields
	public CupTeamInfo teamInfo; // 0x10
	public bool sortPresence; // 0x18
	public UIModelCupMatch <>4__this; // 0x20

	// Methods

	// RVA: 0x47EEEB0 Offset: 0x47EEEB0 VA: 0x47EEEB0
	public void .ctor() { }

	// RVA: 0x47EEEB8 Offset: 0x47EEEB8 VA: 0x47EEEB8
	internal int <SortTeamMember>b__0(UIModelCupMatch.AccountInfoBasicWithCupInfo e, UIModelCupMatch.AccountInfoBasicWithCupInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass192_0 // TypeDefIndex: 25805
{

	// Fields
	public GroupMemberInfo member; // 0x10

	// Methods

	// RVA: 0x47EF054 Offset: 0x47EF054 VA: 0x47EF054
	public void .ctor() { }

	// RVA: 0x47EF05C Offset: 0x47EF05C VA: 0x47EF05C
	internal bool <HasNonTeamMemberPlayerInGroup>b__0(UIModelCupMatch.AccountInfoBasicWithCupInfo m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass227_0 // TypeDefIndex: 25806
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18

	// Methods

	// RVA: 0x47EF094 Offset: 0x47EF094 VA: 0x47EF094
	public void .ctor() { }

	// RVA: 0x47EF09C Offset: 0x47EF09C VA: 0x47EF09C
	internal void <RequestCreateTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass228_0 // TypeDefIndex: 25807
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public ulong friendID; // 0x18
	public int key; // 0x20
	public ulong teamID; // 0x28

	// Methods

	// RVA: 0x47EF284 Offset: 0x47EF284 VA: 0x47EF284
	public void .ctor() { }

	// RVA: 0x47EF28C Offset: 0x47EF28C VA: 0x47EF28C
	internal void <RequestJoinTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass230_0 // TypeDefIndex: 25808
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18

	// Methods

	// RVA: 0x47EF5B4 Offset: 0x47EF5B4 VA: 0x47EF5B4
	public void .ctor() { }

	// RVA: 0x47EF5BC Offset: 0x47EF5BC VA: 0x47EF5BC
	internal void <RequestModifyTeamInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass231_0 // TypeDefIndex: 25809
{

	// Fields
	public ulong teamID; // 0x10
	public UIModelCupMatch <>4__this; // 0x18
	public int key; // 0x20
	public bool requestTeamApplication; // 0x24

	// Methods

	// RVA: 0x47EF6E0 Offset: 0x47EF6E0 VA: 0x47EF6E0
	public void .ctor() { }

	// RVA: 0x47EF6E8 Offset: 0x47EF6E8 VA: 0x47EF6E8
	internal void <RequestTeamInfoByTeamID>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass233_0 // TypeDefIndex: 25810
{

	// Fields
	public ulong teamID; // 0x10
	public CSCupTeamIDReq req; // 0x18
	public UIModelCupMatch <>4__this; // 0x20
	public int key; // 0x28
	public bool requestTeamMemberPresence; // 0x2C
	public bool forcePresence; // 0x2D

	// Methods

	// RVA: 0x47EF9CC Offset: 0x47EF9CC VA: 0x47EF9CC
	public void .ctor() { }

	// RVA: 0x47EF9D4 Offset: 0x47EF9D4 VA: 0x47EF9D4
	internal void <RequestTeamMembers>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass234_0 // TypeDefIndex: 25811
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18
	public bool toNewTeam; // 0x1C
	public bool requestApproveJoinTeamInvitation; // 0x1D
	public ulong inviter; // 0x20
	public ulong inviterTeam; // 0x28

	// Methods

	// RVA: 0x47EFE78 Offset: 0x47EFE78 VA: 0x47EFE78
	public void .ctor() { }

	// RVA: 0x47EFE80 Offset: 0x47EFE80 VA: 0x47EFE80
	internal void <RequestQuitTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_0 // TypeDefIndex: 25812
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18
	public bool toNewTeam; // 0x1C
	public bool requestApproveJoinTeamInvitation; // 0x1D
	public ulong inviter; // 0x20
	public ulong inviterTeam; // 0x28

	// Methods

	// RVA: 0x47F03A4 Offset: 0x47F03A4 VA: 0x47F03A4
	public void .ctor() { }

	// RVA: 0x47F03AC Offset: 0x47F03AC VA: 0x47F03AC
	internal void <RequestDismissTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass236_0 // TypeDefIndex: 25813
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18

	// Methods

	// RVA: 0x47F08D8 Offset: 0x47F08D8 VA: 0x47F08D8
	public void .ctor() { }

	// RVA: 0x47F08E0 Offset: 0x47F08E0 VA: 0x47F08E0
	internal void <RequestTeamApplicantList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass236_1 // TypeDefIndex: 25814
{

	// Fields
	public UIModelCupMatch.AccountInfoBasicWithCupInfo info; // 0x10

	// Methods

	// RVA: 0x47F0E04 Offset: 0x47F0E04 VA: 0x47F0E04
	public void .ctor() { }

	// RVA: 0x47F0E0C Offset: 0x47F0E0C VA: 0x47F0E0C
	internal bool <RequestTeamApplicantList>b__1(CupTeamApplicantRes member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass237_0 // TypeDefIndex: 25815
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public uint type; // 0x18
	public uint id; // 0x1C

	// Methods

	// RVA: 0x47F0E44 Offset: 0x47F0E44 VA: 0x47F0E44
	public void .ctor() { }

	// RVA: 0x47F0E4C Offset: 0x47F0E4C VA: 0x47F0E4C
	internal void <RequestInvitationList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass237_1 // TypeDefIndex: 25816
{

	// Fields
	public UIModelCupMatch.AccountInfoBasicWithCupInfo info; // 0x10

	// Methods

	// RVA: 0x47F137C Offset: 0x47F137C VA: 0x47F137C
	public void .ctor() { }

	// RVA: 0x47F1384 Offset: 0x47F1384 VA: 0x47F1384
	internal bool <RequestInvitationList>b__1(CupTeamInvitationRes member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass238_0 // TypeDefIndex: 25817
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18

	// Methods

	// RVA: 0x47F13BC Offset: 0x47F13BC VA: 0x47F13BC
	public void .ctor() { }

	// RVA: 0x47F13C4 Offset: 0x47F13C4 VA: 0x47F13C4
	internal void <RequestInvitedIdList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass239_0 // TypeDefIndex: 25818
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18
	public ulong teamID; // 0x20
	public CSApproveJoinCupTeamApplicationReq req; // 0x28

	// Methods

	// RVA: 0x47F1904 Offset: 0x47F1904 VA: 0x47F1904
	public void .ctor() { }

	// RVA: 0x47F190C Offset: 0x47F190C VA: 0x47F190C
	internal void <RequestApproveApplication>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass240_0 // TypeDefIndex: 25819
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18
	public CSApproveJoinCupTeamApplicationReq req; // 0x20
	public UIModelCupMatch.AccountInfoBasicWithCupInfo basicInfoWithCupTier; // 0x28

	// Methods

	// RVA: 0x47F1DB8 Offset: 0x47F1DB8 VA: 0x47F1DB8
	public void .ctor() { }

	// RVA: 0x47F1DC0 Offset: 0x47F1DC0 VA: 0x47F1DC0
	internal void <RequestApproveApplication>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass241_0 // TypeDefIndex: 25820
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18
	public ulong[] applicantIDs; // 0x20
	public Predicate<UIModelCupMatch.AccountInfoBasicWithCupInfo> <>9__1; // 0x28

	// Methods

	// RVA: 0x47F2418 Offset: 0x47F2418 VA: 0x47F2418
	public void .ctor() { }

	// RVA: 0x47F2420 Offset: 0x47F2420 VA: 0x47F2420
	internal void <RequestDeclineApplication>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x47F265C Offset: 0x47F265C VA: 0x47F265C
	internal bool <RequestDeclineApplication>b__1(UIModelCupMatch.AccountInfoBasicWithCupInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass242_0 // TypeDefIndex: 25821
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public ulong inviteeID; // 0x18
	public int key; // 0x20

	// Methods

	// RVA: 0x47F26C8 Offset: 0x47F26C8 VA: 0x47F26C8
	public void .ctor() { }

	// RVA: 0x47F26D0 Offset: 0x47F26D0 VA: 0x47F26D0
	internal void <RequestInvite>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_0 // TypeDefIndex: 25822
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18
	public ulong inviterTeam; // 0x20
	public ulong inviter; // 0x28
	public Predicate<UIModelCupMatch.AccountInfoBasicWithCupInfo> <>9__1; // 0x30
	public Predicate<UIModelCupMatch.AccountInfoBasicWithCupInfo> <>9__2; // 0x38

	// Methods

	// RVA: 0x47F2894 Offset: 0x47F2894 VA: 0x47F2894
	public void .ctor() { }

	// RVA: 0x47F289C Offset: 0x47F289C VA: 0x47F289C
	internal void <RequestApproveJoinTeamInvitation>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x47F2CD8 Offset: 0x47F2CD8 VA: 0x47F2CD8
	internal bool <RequestApproveJoinTeamInvitation>b__1(UIModelCupMatch.AccountInfoBasicWithCupInfo e) { }

	// RVA: 0x47F2D08 Offset: 0x47F2D08 VA: 0x47F2D08
	internal bool <RequestApproveJoinTeamInvitation>b__2(UIModelCupMatch.AccountInfoBasicWithCupInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass244_0 // TypeDefIndex: 25823
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18
	public ulong[] inviterIDs; // 0x20
	public Predicate<UIModelCupMatch.AccountInfoBasicWithCupInfo> <>9__1; // 0x28

	// Methods

	// RVA: 0x47F2D38 Offset: 0x47F2D38 VA: 0x47F2D38
	public void .ctor() { }

	// RVA: 0x47F2D40 Offset: 0x47F2D40 VA: 0x47F2D40
	internal void <RequestDeclineJoinTeamInvitation>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x47F2F90 Offset: 0x47F2F90 VA: 0x47F2F90
	internal bool <RequestDeclineJoinTeamInvitation>b__1(UIModelCupMatch.AccountInfoBasicWithCupInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass246_0 // TypeDefIndex: 25824
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18
	public ulong removeeID; // 0x20

	// Methods

	// RVA: 0x47F2FFC Offset: 0x47F2FFC VA: 0x47F2FFC
	public void .ctor() { }

	// RVA: 0x47F3004 Offset: 0x47F3004 VA: 0x47F3004
	internal void <RequestRemoveTeamMember>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass247_0 // TypeDefIndex: 25825
{

	// Fields
	public uint type; // 0x10
	public uint id; // 0x14
	public UIModelCupMatch <>4__this; // 0x18
	public bool isSearch; // 0x20

	// Methods

	// RVA: 0x47F330C Offset: 0x47F330C VA: 0x47F330C
	public void .ctor() { }

	// RVA: 0x47F3314 Offset: 0x47F3314 VA: 0x47F3314
	internal void <RequestAccountCupInfoBundleByAccountIDsOrderly>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass248_0 // TypeDefIndex: 25826
{

	// Fields
	public uint type; // 0x10
	public uint id; // 0x14
	public UIModelCupMatch <>4__this; // 0x18

	// Methods

	// RVA: 0x47F3540 Offset: 0x47F3540 VA: 0x47F3540
	public void .ctor() { }

	// RVA: 0x47F3548 Offset: 0x47F3548 VA: 0x47F3548
	internal void <RequestClaimCupReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass250_0 // TypeDefIndex: 25827
{

	// Fields
	public uint type; // 0x10
	public uint id; // 0x14
	public UIModelCupMatch <>4__this; // 0x18

	// Methods

	// RVA: 0x47F39E8 Offset: 0x47F39E8 VA: 0x47F39E8
	public void .ctor() { }

	// RVA: 0x47F39F0 Offset: 0x47F39F0 VA: 0x47F39F0
	internal void <RequestUseTicket>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass251_0 // TypeDefIndex: 25828
{

	// Fields
	public UIModelCupMatch <>4__this; // 0x10
	public int key; // 0x18

	// Methods

	// RVA: 0x47F3C7C Offset: 0x47F3C7C VA: 0x47F3C7C
	public void .ctor() { }

	// RVA: 0x47F3C84 Offset: 0x47F3C84 VA: 0x47F3C84
	internal void <RequestVerifyAndLockCupTeam>b__1(HttpErrorCode errorCode, object res) { }
}
