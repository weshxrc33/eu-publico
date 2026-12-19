// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIInvitationTipsBoxContentController : UIBaseController // TypeDefIndex: 27817
{

	// Fields
	private UIInvitationTipsBoxContentView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private UIModelCustomRoom m_ModelCustomRoom; // 0xC0
	private UIModelInvitation m_ModelInvitation; // 0xC8
	private UIModelCupMatch m_ModelCupMatch; // 0xD0
	private UIModelWeaponPower m_ModelWeaponPower; // 0xD8
	private UIModelLadderMatch m_ModelLadderMatch; // 0xE0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xE8
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xF0
	private UIModelMatch m_ModelMatch; // 0xF8
	private UIModelPrime m_ModelPrime; // 0x100
	private UIPopMenuSmallControler m_RejectReasonPopMenuController; // 0x108
	private List<PopMenuData> m_RejectReasonPopMenuList; // 0x110
	private Action m_OnOK; // 0x118
	private Action m_OnCancel; // 0x120
	private Action m_OnToggle; // 0x128
	private Action m_OnExpired; // 0x130
	private ulong m_InviterAccountID; // 0x138
	private object m_Data; // 0x140
	private ulong m_InvitationExpiredCallID; // 0x148
	private ulong m_CurrentExpireTimeStamp; // 0x150
	public bool ShouldOut; // 0x158
	public bool IsInAni; // 0x159
	public bool ShouldUp; // 0x15A
	public ulong InvitationID; // 0x160
	private float m_TimeStart; // 0x168
	private ulong m_AccountID; // 0x170
	private string m_NickName; // 0x178
	private int m_Rank; // 0x180
	private float m_RankPoints; // 0x184
	private uint m_PeakRankPos; // 0x188
	private bool m_HasExpired; // 0x18C
	private bool m_UseSpecialTitle; // 0x18D
	private bool m_HasNoResponse; // 0x18E
	private NotifyData m_NotifyData; // 0x190
	private bool NeedQuitSceneEdit; // 0x198
	private UICommonSocialHighlightController m_SocialHighlightCtrl; // 0x1A0
	private UILeaderBoardTitleSingleController m_LeaderBoardTitleCtrl; // 0x1A8
	private UIPopupMessageBoxController m_MesBoxCtrl; // 0x1B0
	private uint m_RefuseReason; // 0x1B8
	private List<RejectReasonData> m_RejectReasonData; // 0x1C0
	private bool m_HasNoResponseKey; // 0x1C8
	private GroupInviteNtf m_InviteNtfData; // 0x1D0
	private GroupJoinRequestNtf m_GroupJoinRequestNtf; // 0x1D8
	private uint m_TimeOutRejectIndex; // 0x1E0
	private TeammateStats m_InviterStats; // 0x1E8
	private UIInvitationTipsBoxContentController.ESameMatchRelationType m_SameMatchRelationType; // 0x1F0
	private bool m_isNeedSkinModCheckPopup; // 0x1F4
	private int m_BiggerClickMaskHeight; // 0x1F8
	private uint m_HeadPic; // 0x1FC
	private string m_ExternalIcon; // 0x200
	private EAccount.ExternalIconStatus m_ExternalIconStatus; // 0x208
	private EAccount.ExternalIconShowType m_ExternalIconShowType; // 0x20C
	private const string NICKNAMEKEY = "T_26_A_NOTI_COM";
	private const string PRIMENICKNAMEKEY = "[x1.5][S0][-]{0}";
	private const string NewFriendInviteTitleKey = "T_38_JQ_TEAM_INVITATION_PLAY";
	private const string NewFriendInviteSoloTextKey = "T_54_D_FRIENDRECOM_TEXT1";
	private const string NewFriendInviteGroupTextKey = "T_54_D_FRIENDRECOM_TEXT2";
	private const string NewFriendInviteTagKey = "T_54_D_FRIENDRECOM_TAG";
	private JAOINJHFCPM m_ChooseMatchMode; // 0x210
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x218
	private GameObject m_PrimeAvatarFrame; // 0x220
	private ResourceID m_AvatarFrameRes; // 0x228
	private uint m_AvatarFrameId; // 0x22C
	private bool m_ShowPrimeAvatarFrame; // 0x230
	private bool m_ShowPrimeInviteBg; // 0x231
	private UISprite m_CurTimeCircle; // 0x238
	private UILabel m_CurTimeLabel; // 0x240
	private UICSPeakTournamentRankIconController m_CSPeakTournamentRankIconController; // 0x248
	private readonly List<UIKDATagConController> m_KDATagControllers; // 0x250
	private const int MAX_KDA_TAG_COUNT = 3;
	private bool m_HasSentSettlementPopupLog; // 0x258
	private FriendAccountInfo m_FriendInfo; // 0x260
	private bool m_ShowReasonReachLimit; // 0x268
	private const uint MAX_REASON_WIDTH = 476;

	// Methods

	// RVA: 0x4F6AA50 Offset: 0x4F6AA50 VA: 0x4F6AA50
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F6AAFC Offset: 0x4F6AAFC VA: 0x4F6AAFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F6BF00 Offset: 0x4F6BF00 VA: 0x4F6BF00 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4F6C074 Offset: 0x4F6C074 VA: 0x4F6C074
	private void Update() { }

	// RVA: 0x4F6C664 Offset: 0x4F6C664 VA: 0x4F6C664
	public object GetData() { }

	// RVA: 0x4F6C6BC Offset: 0x4F6C6BC VA: 0x4F6C6BC
	public int GetRemainingTimeSeconds() { }

	// RVA: 0x4F6C774 Offset: 0x4F6C774 VA: 0x4F6C774
	public void UpdateRank(int rank, uint peakRankPos, bool displayCSPeakPoints = false, uint csPeakTournamentPoints = 0, bool enableLabel2 = false, bool is_BRRank = true, bool isPrime = false, bool isInResult = false) { }

	// RVA: 0x4F6D308 Offset: 0x4F6D308 VA: 0x4F6D308
	private void UpdateTeamInfoLabel(bool show) { }

	// RVA: 0x4F6D5B0 Offset: 0x4F6D5B0 VA: 0x4F6D5B0
	private void OnChangeBlockPlayer() { }

	// RVA: 0x4F6DDF4 Offset: 0x4F6DDF4 VA: 0x4F6DDF4
	private void BeforeSetData(bool changeRejectLabel = false) { }

	// RVA: 0x4F6DF38 Offset: 0x4F6DF38 VA: 0x4F6DF38
	public void SetData(object[] args, ulong time, bool isFirst, ulong invitationID) { }

	// RVA: 0x4F75E0C Offset: 0x4F75E0C VA: 0x4F75E0C
	private void OnSpecialMissionGotoBtnClick() { }

	// RVA: 0x4F74C00 Offset: 0x4F74C00 VA: 0x4F74C00
	private void SetCSRankingSpecialMissionData(CSRankingTaskInfo taskInfo) { }

	// RVA: 0x4F75250 Offset: 0x4F75250 VA: 0x4F75250
	private void SetBRRankingSpecialMissionData(RankingTaskInfo taskInfo) { }

	// RVA: 0x4F76394 Offset: 0x4F76394 VA: 0x4F76394
	private void SetSpecialMissionView() { }

	// RVA: 0x4F73F24 Offset: 0x4F73F24 VA: 0x4F73F24
	private void SetVeteranFriendOnlineData(VeteranFriendOnlineNtf data) { }

	// RVA: 0x4F76684 Offset: 0x4F76684 VA: 0x4F76684
	private void UpdataNickName() { }

	[IDTag(3)]
	// RVA: 0x4F7156C Offset: 0x4F7156C VA: 0x4F7156C
	private void SetUIData(RoomApplyJoinNtf joinData) { }

	// RVA: 0x4F77470 Offset: 0x4F77470 VA: 0x4F77470
	private TeammateStats GetInviterStatsFromLastMatch(ulong accountId, out UIInvitationTipsBoxContentController.ESameMatchRelationType relationType) { }

	// RVA: 0x4F77760 Offset: 0x4F77760 VA: 0x4F77760
	private TeammateStats TryBuildStatsFromMatchPlayer(ulong accountId, ref UIInvitationTipsBoxContentController.ESameMatchRelationType relationType) { }

	// RVA: 0x4F779D4 Offset: 0x4F779D4 VA: 0x4F779D4
	private string GetSameMatchRelationString(UIInvitationTipsBoxContentController.ESameMatchRelationType relationType) { }

	// RVA: 0x4F77AFC Offset: 0x4F77AFC VA: 0x4F77AFC
	private Color GetSameMatchRelationColor(UIInvitationTipsBoxContentController.ESameMatchRelationType relationType) { }

	// RVA: 0x4F77B64 Offset: 0x4F77B64 VA: 0x4F77B64
	private bool SetPlayerKDADisplay(TeammateStats stats) { }

	[IteratorStateMachine]
	// RVA: 0x4F7855C Offset: 0x4F7855C VA: 0x4F7855C
	private IEnumerator DelayRepositionPlayerKDA() { }

	// RVA: 0x4F783D0 Offset: 0x4F783D0 VA: 0x4F783D0
	private void ClearKDATagControllers() { }

	// RVA: 0x4F6D450 Offset: 0x4F6D450 VA: 0x4F6D450
	private void SetPlayerIndexDisplay(TeammateStats stats) { }

	// RVA: 0x4F78608 Offset: 0x4F78608 VA: 0x4F78608
	private void SendSettlementInvitePopupLog(ulong targetId, int opType, int teamSize) { }

	[IDTag(0)]
	// RVA: 0x4F6F270 Offset: 0x4F6F270 VA: 0x4F6F270
	private void SetUIData(GroupInviteNtf inviteNtfData, bool isInResultInvite = false) { }

	// RVA: 0x4F792F0 Offset: 0x4F792F0 VA: 0x4F792F0
	private void OnGroupInviteOK(GroupInviteNtf inviteNtfData, EGroup.InviteChannelType channel, bool isInResultInvite = false) { }

	// RVA: 0x4F788C4 Offset: 0x4F788C4 VA: 0x4F788C4
	private void InitRefuseReason() { }

	// RVA: 0x4F79950 Offset: 0x4F79950 VA: 0x4F79950
	private void SendCancleMessage(ulong accountid) { }

	// RVA: 0x4F70BC4 Offset: 0x4F70BC4 VA: 0x4F70BC4
	private void SetUIDataForHalfwayInvite(RoomWorkshopFriendGameInviteNtf ntf) { }

	[IDTag(1)]
	// RVA: 0x4F702AC Offset: 0x4F702AC VA: 0x4F702AC
	private void SetUIData(RoomInviteNtf inviteNtfData) { }

	[IDTag(2)]
	// RVA: 0x4F70FA0 Offset: 0x4F70FA0 VA: 0x4F70FA0
	private void SetUIData(EsportsCheckinNtf esportsCheckinNtf) { }

	// RVA: 0x4F79BF8 Offset: 0x4F79BF8 VA: 0x4F79BF8
	private void OnRoomInviteOK(RoomInviteNtf inviteNtfData) { }

	[IDTag(9)]
	// RVA: 0x4F7359C Offset: 0x4F7359C VA: 0x4F7359C
	public void SetUIData(RequestJoinCupTeamReq requestJoinCupTeamReq) { }

	[IDTag(8)]
	// RVA: 0x4F731B0 Offset: 0x4F731B0 VA: 0x4F731B0
	public void SetUIData(InviteToCupTeamReq inviteToCupTeamReq) { }

	[IDTag(5)]
	// RVA: 0x4F71F6C Offset: 0x4F71F6C VA: 0x4F71F6C
	public void SetUIData(FriendAccountInfo inviteNtfData) { }

	[IDTag(6)]
	// RVA: 0x4F7280C Offset: 0x4F7280C VA: 0x4F7280C
	public void SetUIData(AccountBriefInfo accountBriefInfo) { }

	[IDTag(7)]
	// RVA: 0x4F72DDC Offset: 0x4F72DDC VA: 0x4F72DDC
	public void SetUIData(RecommendFriendInfo recommendFriend) { }

	[IDTag(4)]
	// RVA: 0x4F71864 Offset: 0x4F71864 VA: 0x4F71864
	private void SetUIData(GroupJoinRequestNtf inviteNtfData, bool isInResultJoin = false) { }

	// RVA: 0x4F7A77C Offset: 0x4F7A77C VA: 0x4F7A77C
	private EPresence.AccountPresence GetFriendInfoPresence() { }

	// RVA: 0x4F7A884 Offset: 0x4F7A884 VA: 0x4F7A884
	private EPresence.SocialPresence GetFriendInfoSocialPresence() { }

	// RVA: 0x4F7A98C Offset: 0x4F7A98C VA: 0x4F7A98C
	private FriendAccountInfo GetVeteranAccountInfo() { }

	// RVA: 0x4F72490 Offset: 0x4F72490 VA: 0x4F72490
	public void SetReservationUIData(FriendAccountInfo inviteInfo) { }

	// RVA: 0x4F742DC Offset: 0x4F742DC VA: 0x4F742DC
	public void SetNewFriendTeamUpInviteData(NewFriendTeamUpInviteData inviteData) { }

	// RVA: 0x4F7AA94 Offset: 0x4F7AA94 VA: 0x4F7AA94
	private void InviteNewFriendTeamUp(FriendAccountInfo friendInfo) { }

	// RVA: 0x4F7B0CC Offset: 0x4F7B0CC VA: 0x4F7B0CC
	private void InviteNewFriendToMyGroup(FriendAccountInfo friendInfo) { }

	// RVA: 0x4F73984 Offset: 0x4F73984 VA: 0x4F73984
	public void SetTeammateRecommendData(TeammateStats stats, bool isBR) { }

	// RVA: 0x4F7B5C8 Offset: 0x4F7B5C8 VA: 0x4F7B5C8
	private void RefuseInvite() { }

	// RVA: 0x4F7B730 Offset: 0x4F7B730 VA: 0x4F7B730
	private void RefuseInviteWithoutLog() { }

	// RVA: 0x4F76C08 Offset: 0x4F76C08 VA: 0x4F76C08
	private void AfterSetData(bool isInResultData = false) { }

	// RVA: 0x4F7B938 Offset: 0x4F7B938 VA: 0x4F7B938
	private void AfterSetInviteToSocialArea() { }

	// RVA: 0x4F76604 Offset: 0x4F76604 VA: 0x4F76604
	private string GetTimeString() { }

	// RVA: 0x4F7BB10 Offset: 0x4F7BB10 VA: 0x4F7BB10
	private void OnClickName() { }

	// RVA: 0x4F7BCE4 Offset: 0x4F7BCE4 VA: 0x4F7BCE4
	private void OnClickOK() { }

	// RVA: 0x4F7C224 Offset: 0x4F7C224 VA: 0x4F7C224
	private void OnClickCancel() { }

	// RVA: 0x4F6C230 Offset: 0x4F6C230 VA: 0x4F6C230
	public void OnTipsBoxClose() { }

	// RVA: 0x4F7C29C Offset: 0x4F7C29C VA: 0x4F7C29C
	private void OnClickToggle() { }

	// RVA: 0x4F7C318 Offset: 0x4F7C318 VA: 0x4F7C318
	private void AnimEvtHandler(string data) { }

	// RVA: 0x4F7C70C Offset: 0x4F7C70C VA: 0x4F7C70C
	public void SetContentDepth(int depth) { }

	// RVA: 0x4F7BA70 Offset: 0x4F7BA70 VA: 0x4F7BA70
	private int GetCurrentExpireLeftSeconds() { }

	// RVA: 0x4F7C864 Offset: 0x4F7C864 VA: 0x4F7C864
	public void PlayUpAni() { }

	[IDTag(1)]
	// RVA: 0x4F7A084 Offset: 0x4F7A084 VA: 0x4F7A084
	private bool UpdateSocialHighlight(List<SocialHighLight> socialHighlights) { }

	[IDTag(0)]
	// RVA: 0x4F78B28 Offset: 0x4F78B28 VA: 0x4F78B28
	private bool UpdateSocialHighlight(List<SocialHighLight> socialHighlights) { }

	[IDTag(1)]
	// RVA: 0x4F7A380 Offset: 0x4F7A380 VA: 0x4F7A380
	private void UpdateLeaderBoardTitle(LeaderboardTitleInfo leaderboard_titles, uint peakRankPos, uint csPeakRankPos, ulong accountID, string region) { }

	[IDTag(0)]
	// RVA: 0x4F78E24 Offset: 0x4F78E24 VA: 0x4F78E24
	private void UpdateLeaderBoardTitle(LeaderboardTitleInfo leaderboard_titles, uint peakRankPos, uint csPeakRankPos, ulong accountID, string region) { }

	// RVA: 0x4F79E50 Offset: 0x4F79E50 VA: 0x4F79E50
	private bool UpdateCommonFriend() { }

	// RVA: 0x4F758A0 Offset: 0x4F758A0 VA: 0x4F758A0
	private void SetInviteToTrainingMode(InviteSocialNtf inviteSocialNtf, bool isSocialArea) { }

	// RVA: 0x4F7965C Offset: 0x4F7965C VA: 0x4F7965C
	private void InitTipsBoxForGroupInvitation() { }

	// RVA: 0x4F7CA9C Offset: 0x4F7CA9C VA: 0x4F7CA9C
	private void GenerateRejectReasonFilterData() { }

	// RVA: 0x4F7C914 Offset: 0x4F7C914 VA: 0x4F7C914
	private void OnStateSelect(object obj) { }

	// RVA: 0x4F7CEAC Offset: 0x4F7CEAC VA: 0x4F7CEAC
	private void InviteVeteranFriend() { }

	// RVA: 0x4F7D51C Offset: 0x4F7D51C VA: 0x4F7D51C
	private bool IsRoomLimit() { }

	// RVA: 0x4F767BC Offset: 0x4F767BC VA: 0x4F767BC
	private void UpdateHeadPic() { }

	[IDTag(0)]
	// RVA: 0x4F772E0 Offset: 0x4F772E0 VA: 0x4F772E0
	private void RefreshPrime(PrimePrivilegeDetail primeInfo, ref uint primeLevel, ref bool hasBadgePrivilege) { }

	[IDTag(1)]
	// RVA: 0x4F768E4 Offset: 0x4F768E4 VA: 0x4F768E4
	private void RefreshPrime(PrimePrivilegeDetail primeInfo, ref uint primeLevel, ref bool hasBadgePrivilege) { }

	// RVA: 0x4F7D760 Offset: 0x4F7D760 VA: 0x4F7D760
	private void RefreshPrimeAvatarFrame() { }

	[IteratorStateMachine]
	// RVA: 0x4F79220 Offset: 0x4F79220 VA: 0x4F79220
	private IEnumerator ShowCommonFriendAndSocialLight(RankingStatsSummary stats) { }

	// RVA: 0x4F7DD64 Offset: 0x4F7DD64 VA: 0x4F7DD64
	private void CheckShowMaxLimit(UIBaseController ctrl) { }

	// RVA: 0x4F7DE7C Offset: 0x4F7DE7C VA: 0x4F7DE7C
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x4F76A04 Offset: 0x4F76A04 VA: 0x4F76A04
	public void RefreshPrivilegeIcon(BadgeInfoLobby badgeInfo, uint role, uint primeLevel, bool hasBadgePrivilege) { }

	// RVA: 0x4F7E204 Offset: 0x4F7E204 VA: 0x4F7E204
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4F7E3AC Offset: 0x4F7E3AC VA: 0x4F7E3AC
	private void <SetCSRankingSpecialMissionData>b__84_2() { }

	[CompilerGenerated]
	// RVA: 0x4F7E3E4 Offset: 0x4F7E3E4 VA: 0x4F7E3E4
	private void <SetBRRankingSpecialMissionData>b__85_2() { }

	[CompilerGenerated]
	// RVA: 0x4F7E41C Offset: 0x4F7E41C VA: 0x4F7E41C
	private void <SetSpecialMissionView>b__86_0() { }

	[CompilerGenerated]
	// RVA: 0x4F7E4AC Offset: 0x4F7E4AC VA: 0x4F7E4AC
	private void <SetVeteranFriendOnlineData>b__87_0() { }

	[CompilerGenerated]
	// RVA: 0x4F7E578 Offset: 0x4F7E578 VA: 0x4F7E578
	private void <SetUIData>b__89_0() { }

	[CompilerGenerated]
	// RVA: 0x4F7E780 Offset: 0x4F7E780 VA: 0x4F7E780
	private void <SetUIData>b__89_1() { }

	[CompilerGenerated]
	// RVA: 0x4F7E804 Offset: 0x4F7E804 VA: 0x4F7E804
	private void <AfterSetData>b__126_0() { }

	// RVA: 0x4F7E894 Offset: 0x4F7E894 VA: 0x4F7E894
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F7E89C Offset: 0x4F7E89C VA: 0x4F7E89C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESameMatchRelationType // TypeDefIndex: 27796
{

	// Fields
	public int value__; // 0x0
	public const UIInvitationTipsBoxContentController.ESameMatchRelationType Unknown = 0;
	public const UIInvitationTipsBoxContentController.ESameMatchRelationType Teammate = 1;
	public const UIInvitationTipsBoxContentController.ESameMatchRelationType Enemy = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class KDAItem // TypeDefIndex: 27797
{

	// Fields
	public string Name; // 0x10
	public uint Value; // 0x18
	public uint Threshold; // 0x1C
	public int Priority; // 0x20

	// Methods

	// RVA: 0x4F8960C Offset: 0x4F8960C VA: 0x4F8960C
	public void .ctor(string name, uint value, uint threshold, int priority) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27798
{

	// Fields
	public static readonly UIInvitationTipsBoxContentController.<>c <>9; // 0x0
	public static Predicate<uint> <>9__84_0; // 0x8
	public static Converter<uint, object> <>9__84_1; // 0x10
	public static Predicate<uint> <>9__85_0; // 0x18
	public static Converter<uint, object> <>9__85_1; // 0x20
	public static Action <>9__87_1; // 0x28
	public static Action <>9__87_2; // 0x30
	public static Comparison<UIInvitationTipsBoxContentController.KDAItem> <>9__95_0; // 0x38
	public static Action <>9__106_7; // 0x40
	public static Action <>9__106_13; // 0x48
	public static Action <>9__111_3; // 0x50
	public static Action <>9__112_3; // 0x58
	public static Action <>9__123_1; // 0x60
	public static Action <>9__123_2; // 0x68

	// Methods

	// RVA: 0x4F89668 Offset: 0x4F89668 VA: 0x4F89668
	private static void .cctor() { }

	// RVA: 0x4F896CC Offset: 0x4F896CC VA: 0x4F896CC
	public void .ctor() { }

	// RVA: 0x4F896D4 Offset: 0x4F896D4 VA: 0x4F896D4
	internal bool <SetCSRankingSpecialMissionData>b__84_0(uint i) { }

	// RVA: 0x4F896E0 Offset: 0x4F896E0 VA: 0x4F896E0
	internal object <SetCSRankingSpecialMissionData>b__84_1(uint s) { }

	// RVA: 0x4F89744 Offset: 0x4F89744 VA: 0x4F89744
	internal bool <SetBRRankingSpecialMissionData>b__85_0(uint i) { }

	// RVA: 0x4F89750 Offset: 0x4F89750 VA: 0x4F89750
	internal object <SetBRRankingSpecialMissionData>b__85_1(uint s) { }

	// RVA: 0x4F897B4 Offset: 0x4F897B4 VA: 0x4F897B4
	internal void <SetVeteranFriendOnlineData>b__87_1() { }

	// RVA: 0x4F89884 Offset: 0x4F89884 VA: 0x4F89884
	internal void <SetVeteranFriendOnlineData>b__87_2() { }

	// RVA: 0x4F89954 Offset: 0x4F89954 VA: 0x4F89954
	internal int <SetPlayerKDADisplay>b__95_0(UIInvitationTipsBoxContentController.KDAItem a, UIInvitationTipsBoxContentController.KDAItem b) { }

	// RVA: 0x4F89980 Offset: 0x4F89980 VA: 0x4F89980
	internal void <SetUIData>b__106_7() { }

	// RVA: 0x4F89AD8 Offset: 0x4F89AD8 VA: 0x4F89AD8
	internal void <SetUIData>b__106_13() { }

	// RVA: 0x4F89C30 Offset: 0x4F89C30 VA: 0x4F89C30
	internal void <SetUIData>b__111_3() { }

	// RVA: 0x4F89D4C Offset: 0x4F89D4C VA: 0x4F89D4C
	internal void <SetUIData>b__112_3() { }

	// RVA: 0x4F89E68 Offset: 0x4F89E68 VA: 0x4F89E68
	internal void <SetTeammateRecommendData>b__123_1() { }

	// RVA: 0x4F89E6C Offset: 0x4F89E6C VA: 0x4F89E6C
	internal void <SetTeammateRecommendData>b__123_2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass101_0 // TypeDefIndex: 27799
{

	// Fields
	public UIInvitationTipsBoxContentController <>4__this; // 0x10
	public GroupInviteNtf inviteNtfData; // 0x18
	public EGroup.InviteChannelType channel; // 0x20
	public bool isInResultInvite; // 0x24
	public Action <>9__5; // 0x28
	public Action <>9__6; // 0x30
	public Action <>9__7; // 0x38
	public Action <>9__8; // 0x40

	// Methods

	// RVA: 0x4F89E70 Offset: 0x4F89E70 VA: 0x4F89E70
	public void .ctor() { }

	// RVA: 0x4F89E78 Offset: 0x4F89E78 VA: 0x4F89E78
	internal bool <SetUIData>b__4(RankingStatsSummary a) { }

	// RVA: 0x4F89EC4 Offset: 0x4F89EC4 VA: 0x4F89EC4
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8A7C4 Offset: 0x4F8A7C4 VA: 0x4F8A7C4
	internal void <SetUIData>b__5() { }

	// RVA: 0x4F8A7F0 Offset: 0x4F8A7F0 VA: 0x4F8A7F0
	internal void <SetUIData>b__6() { }

	// RVA: 0x4F8A814 Offset: 0x4F8A814 VA: 0x4F8A814
	internal void <SetUIData>b__7() { }

	// RVA: 0x4F8A840 Offset: 0x4F8A840 VA: 0x4F8A840
	internal void <SetUIData>b__8() { }

	// RVA: 0x4F8A864 Offset: 0x4F8A864 VA: 0x4F8A864
	internal void <SetUIData>b__1() { }

	// RVA: 0x4F8AB34 Offset: 0x4F8AB34 VA: 0x4F8AB34
	internal void <SetUIData>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass101_1 // TypeDefIndex: 27800
{

	// Fields
	public List<int> difficultys; // 0x10
	public string mapMode; // 0x18
	public UIInvitationTipsBoxContentController.<>c__DisplayClass101_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x4F8ABC0 Offset: 0x4F8ABC0 VA: 0x4F8ABC0
	public void .ctor() { }

	// RVA: 0x4F8ABC8 Offset: 0x4F8ABC8 VA: 0x4F8ABC8
	internal void <SetUIData>b__3(WorkshopBasicInfo res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 27801
{

	// Fields
	public RoomWorkshopFriendGameInviteNtf ntf; // 0x10

	// Methods

	// RVA: 0x4F8AE00 Offset: 0x4F8AE00 VA: 0x4F8AE00
	public void .ctor() { }

	// RVA: 0x4F8AE08 Offset: 0x4F8AE08 VA: 0x4F8AE08
	internal void <SetUIDataForHalfwayInvite>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 27802
{

	// Fields
	public UIInvitationTipsBoxContentController <>4__this; // 0x10
	public RoomInviteNtf inviteNtfData; // 0x18
	public Action <>9__4; // 0x20
	public Action <>9__5; // 0x28
	public Action <>9__6; // 0x30
	public Action <>9__10; // 0x38
	public Action <>9__11; // 0x40
	public Action <>9__12; // 0x48

	// Methods

	// RVA: 0x4F8AE6C Offset: 0x4F8AE6C VA: 0x4F8AE6C
	public void .ctor() { }

	// RVA: 0x4F8AE74 Offset: 0x4F8AE74 VA: 0x4F8AE74
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8AEB4 Offset: 0x4F8AEB4 VA: 0x4F8AEB4
	internal void <SetUIData>b__1() { }

	// RVA: 0x4F8B6F4 Offset: 0x4F8B6F4 VA: 0x4F8B6F4
	internal void <SetUIData>b__4() { }

	// RVA: 0x4F8B718 Offset: 0x4F8B718 VA: 0x4F8B718
	internal void <SetUIData>b__5() { }

	// RVA: 0x4F8B8C4 Offset: 0x4F8B8C4 VA: 0x4F8B8C4
	internal void <SetUIData>b__6() { }

	// RVA: 0x4F8B8E8 Offset: 0x4F8B8E8 VA: 0x4F8B8E8
	internal void <SetUIData>b__2() { }

	// RVA: 0x4F8BA94 Offset: 0x4F8BA94 VA: 0x4F8BA94
	internal void <SetUIData>b__3() { }

	// RVA: 0x4F8BB18 Offset: 0x4F8BB18 VA: 0x4F8BB18
	internal void <SetUIData>b__8() { }

	// RVA: 0x4F8C334 Offset: 0x4F8C334 VA: 0x4F8C334
	internal void <SetUIData>b__10() { }

	// RVA: 0x4F8C358 Offset: 0x4F8C358 VA: 0x4F8C358
	internal void <SetUIData>b__11() { }

	// RVA: 0x4F8C504 Offset: 0x4F8C504 VA: 0x4F8C504
	internal void <SetUIData>b__12() { }

	// RVA: 0x4F8C528 Offset: 0x4F8C528 VA: 0x4F8C528
	internal void <SetUIData>b__9() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 27803
{

	// Fields
	public UIInvitationTipsBoxContentController <>4__this; // 0x10
	public EsportsCheckinNtf esportsCheckinNtf; // 0x18

	// Methods

	// RVA: 0x4F8C6D4 Offset: 0x4F8C6D4 VA: 0x4F8C6D4
	public void .ctor() { }

	// RVA: 0x4F8C6DC Offset: 0x4F8C6DC VA: 0x4F8C6DC
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8C71C Offset: 0x4F8C71C VA: 0x4F8C71C
	internal void <SetUIData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 27804
{

	// Fields
	public UIInvitationTipsBoxContentController <>4__this; // 0x10
	public int cupKey; // 0x18

	// Methods

	// RVA: 0x4F8C880 Offset: 0x4F8C880 VA: 0x4F8C880
	public void .ctor() { }

	// RVA: 0x4F8C888 Offset: 0x4F8C888 VA: 0x4F8C888
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8C9B0 Offset: 0x4F8C9B0 VA: 0x4F8C9B0
	internal void <SetUIData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass110_0 // TypeDefIndex: 27805
{

	// Fields
	public UIInvitationTipsBoxContentController <>4__this; // 0x10
	public int cupKey; // 0x18
	public ulong teamID; // 0x20
	public Action <>9__2; // 0x28

	// Methods

	// RVA: 0x4F8CB0C Offset: 0x4F8CB0C VA: 0x4F8CB0C
	public void .ctor() { }

	// RVA: 0x4F8CB14 Offset: 0x4F8CB14 VA: 0x4F8CB14
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8CEA4 Offset: 0x4F8CEA4 VA: 0x4F8CEA4
	internal void <SetUIData>b__2() { }

	// RVA: 0x4F8D038 Offset: 0x4F8D038 VA: 0x4F8D038
	internal void <SetUIData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass111_0 // TypeDefIndex: 27806
{

	// Fields
	public FriendAccountInfo inviteNtfData; // 0x10
	public UIInvitationTipsBoxContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x4F8D194 Offset: 0x4F8D194 VA: 0x4F8D194
	public void .ctor() { }

	// RVA: 0x4F8D19C Offset: 0x4F8D19C VA: 0x4F8D19C
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8D5D4 Offset: 0x4F8D5D4 VA: 0x4F8D5D4
	internal void <SetUIData>b__1() { }

	// RVA: 0x4F8D878 Offset: 0x4F8D878 VA: 0x4F8D878
	internal void <SetUIData>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass112_0 // TypeDefIndex: 27807
{

	// Fields
	public FriendAccountInfo inviteNtfData; // 0x10
	public UIInvitationTipsBoxContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x4F8DAC0 Offset: 0x4F8DAC0 VA: 0x4F8DAC0
	public void .ctor() { }

	// RVA: 0x4F8DAC8 Offset: 0x4F8DAC8 VA: 0x4F8DAC8
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8DF00 Offset: 0x4F8DF00 VA: 0x4F8DF00
	internal void <SetUIData>b__1() { }

	// RVA: 0x4F8E1A4 Offset: 0x4F8E1A4 VA: 0x4F8E1A4
	internal void <SetUIData>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 27808
{

	// Fields
	public RecommendFriendInfo recommendFriend; // 0x10
	public UIInvitationTipsBoxContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x4F8E3EC Offset: 0x4F8E3EC VA: 0x4F8E3EC
	public void .ctor() { }

	// RVA: 0x4F8E3F4 Offset: 0x4F8E3F4 VA: 0x4F8E3F4
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8E688 Offset: 0x4F8E688 VA: 0x4F8E688
	internal void <SetUIData>b__1() { }

	// RVA: 0x4F8E6F4 Offset: 0x4F8E6F4 VA: 0x4F8E6F4
	internal void <SetUIData>b__2() { }

	// RVA: 0x4F8E850 Offset: 0x4F8E850 VA: 0x4F8E850
	internal void <SetUIData>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass114_0 // TypeDefIndex: 27809
{

	// Fields
	public UIInvitationTipsBoxContentController <>4__this; // 0x10
	public GroupJoinRequestNtf inviteNtfData; // 0x18

	// Methods

	// RVA: 0x4F8E8BC Offset: 0x4F8E8BC VA: 0x4F8E8BC
	public void .ctor() { }

	// RVA: 0x4F8E8C4 Offset: 0x4F8E8C4 VA: 0x4F8E8C4
	internal void <SetUIData>b__0() { }

	// RVA: 0x4F8EB0C Offset: 0x4F8EB0C VA: 0x4F8EB0C
	internal void <SetUIData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 27810
{

	// Fields
	public UIInvitationTipsBoxContentController <>4__this; // 0x10
	public EPresence.AccountPresence presence; // 0x18
	public EPresence.SocialPresence socialPresence; // 0x1C

	// Methods

	// RVA: 0x4F8ECA8 Offset: 0x4F8ECA8 VA: 0x4F8ECA8
	public void .ctor() { }

	// RVA: 0x4F8ECB0 Offset: 0x4F8ECB0 VA: 0x4F8ECB0
	internal void <SetReservationUIData>b__0() { }

	// RVA: 0x4F8F4C8 Offset: 0x4F8F4C8 VA: 0x4F8F4C8
	internal void <SetReservationUIData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 27811
{

	// Fields
	public UIInvitationTipsBoxContentController <>4__this; // 0x10
	public FriendAccountInfo friendInfo; // 0x18

	// Methods

	// RVA: 0x4F8F6F0 Offset: 0x4F8F6F0 VA: 0x4F8F6F0
	public void .ctor() { }

	// RVA: 0x4F8F6F8 Offset: 0x4F8F6F8 VA: 0x4F8F6F8
	internal void <SetNewFriendTeamUpInviteData>b__0() { }

	// RVA: 0x4F8F7A4 Offset: 0x4F8F7A4 VA: 0x4F8F7A4
	internal void <SetNewFriendTeamUpInviteData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 27812
{

	// Fields
	public TeammateStats stats; // 0x10

	// Methods

	// RVA: 0x4F8F7C8 Offset: 0x4F8F7C8 VA: 0x4F8F7C8
	public void .ctor() { }

	// RVA: 0x4F8F7D0 Offset: 0x4F8F7D0 VA: 0x4F8F7D0
	internal void <SetTeammateRecommendData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass143_0 // TypeDefIndex: 27813
{

	// Fields
	public InviteSocialNtf inviteSocialNtf; // 0x10
	public bool isSocialArea; // 0x18
	public UIInvitationTipsBoxContentController <>4__this; // 0x20
	public ulong accountId; // 0x28

	// Methods

	// RVA: 0x4F8F9FC Offset: 0x4F8F9FC VA: 0x4F8F9FC
	public void .ctor() { }

	// RVA: 0x4F8FA04 Offset: 0x4F8FA04 VA: 0x4F8FA04
	internal void <SetInviteToTrainingMode>b__0() { }

	// RVA: 0x4F8FD54 Offset: 0x4F8FD54 VA: 0x4F8FD54
	internal void <SetInviteToTrainingMode>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 27814
{

	// Fields
	public ulong veteranAccountId; // 0x10

	// Methods

	// RVA: 0x4F8FE98 Offset: 0x4F8FE98 VA: 0x4F8FE98
	public void .ctor() { }

	// RVA: 0x4F8FEA0 Offset: 0x4F8FEA0 VA: 0x4F8FEA0
	internal bool <IsRoomLimit>b__0(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRepositionPlayerKDA>d__96 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27815
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInvitationTipsBoxContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F8FEC4 Offset: 0x4F8FEC4 VA: 0x4F8FEC4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F8FEF0 Offset: 0x4F8FEF0 VA: 0x4F8FEF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F8FEF4 Offset: 0x4F8FEF4 VA: 0x4F8FEF4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F8FF94 Offset: 0x4F8FF94 VA: 0x4F8FF94 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F8FF9C Offset: 0x4F8FF9C VA: 0x4F8FF9C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F8FFDC Offset: 0x4F8FFDC VA: 0x4F8FFDC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowCommonFriendAndSocialLight>d__153 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27816
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInvitationTipsBoxContentController <>4__this; // 0x20
	public RankingStatsSummary stats; // 0x28
	private bool <isBr>5__2; // 0x30
	private TeamUpRecommendConfigDesc <config>5__3; // 0x38
	private UITeamUpRecommendReasonItemController <ctrl>5__4; // 0x40
	private List.Enumerator<SocialHighLight> <>7__wrap4; // 0x48
	private UILeaderBoardTitleIconController <weaponTitleCtrl>5__6; // 0x60
	private UISocialHighlightIconController <highLightCtrl>5__7; // 0x68

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F8FFE4 Offset: 0x4F8FFE4 VA: 0x4F8FFE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F90010 Offset: 0x4F90010 VA: 0x4F90010 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F90094 Offset: 0x4F90094 VA: 0x4F90094 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x4F91098 Offset: 0x4F91098 VA: 0x4F91098
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x4F91128 Offset: 0x4F91128 VA: 0x4F91128 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F91130 Offset: 0x4F91130 VA: 0x4F91130 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F91170 Offset: 0x4F91170 VA: 0x4F91170 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
