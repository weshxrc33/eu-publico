// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewBriefProfileInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22813
{

	// Fields
	private uint DisconnectDelayCallId; // 0xAC
	private bool m_IsDisconnected; // 0xB0
	private UINewBriefProfileInfoView m_View; // 0xB8
	private bool m_isSelf; // 0xC0
	private string m_NickName; // 0xC8
	private ulong m_AccountID; // 0xD0
	private bool m_IsMute; // 0xD8
	private bool m_IsMemberVoiceRestricted; // 0xD9
	private bool m_MicNodeRequested; // 0xDA
	private int m_MemberIndex; // 0xDC
	private uint m_RankLimitVFXDelayCall; // 0xE0
	private GroupMemberInfo m_MemInfo; // 0xE8
	private UINewGroupMemberVoiceInfoController m_Voice; // 0xF0
	private UIBRRankIconController m_BRRankIconController; // 0xF8
	private UICSRankIconController m_CSRankIconController; // 0x100
	private UIHippoCrisisRankIconController m_HCRankIconController; // 0x108
	private UILimitedTimeRankIconController m_LimitedTimeRankIconController; // 0x110
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x118
	private float m_ladderIconSize; // 0x120
	private UIModelGroup m_ModelGroup; // 0x128
	private UICSPeakTournamentRankIconController m_CSPeakTournamentController; // 0x130
	private UILadderMatchSeasonCertificationMedalController m_SeasonCertificationMedalCtrl; // 0x138
	private UIBaseGroupMemberInfoController.InviteClickCallBack m_CallBack; // 0x140
	private List<GameObject> m_AutoScrollGameObjects; // 0x148
	private bool m_HasFetchedInGamePresence; // 0x150
	private uint m_CachedGameMode; // 0x154
	private uint m_CachedMatchMode; // 0x158
	private uint m_CachedMapID; // 0x15C
	private uint m_DelayHideNoMicStatusId; // 0x160
	private float m_DelayHideNoMicStatusTime; // 0x164
	private const int PRIVILEGE_ICON_WIDTH = 23;

	// Properties
	public bool IsMute { get; set; }

	// Methods

	// RVA: 0x3C74830 Offset: 0x3C74830 VA: 0x3C74830
	public bool get_IsMute() { }

	// RVA: 0x3C74890 Offset: 0x3C74890 VA: 0x3C74890
	public void set_IsMute(bool value) { }

	// RVA: 0x3C748F8 Offset: 0x3C748F8 VA: 0x3C748F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C749A4 Offset: 0x3C749A4 VA: 0x3C749A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C758E4 Offset: 0x3C758E4 VA: 0x3C758E4
	public void SetIsHippo(bool isShowHippoLobby) { }

	// RVA: 0x3C75A1C Offset: 0x3C75A1C VA: 0x3C75A1C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C75BB8 Offset: 0x3C75BB8 VA: 0x3C75BB8
	private bool OnEscapeClick() { }

	// RVA: 0x3C75CFC Offset: 0x3C75CFC VA: 0x3C75CFC
	public void StreakScroll(uint streakScrollIndex) { }

	// RVA: 0x3C75DF8 Offset: 0x3C75DF8 VA: 0x3C75DF8
	public void SetMemberIndex(int memberIndex) { }

	// RVA: 0x3C75E60 Offset: 0x3C75E60 VA: 0x3C75E60
	public void SetUIData(GroupMemberInfo info, bool leader) { }

	// RVA: 0x3C7764C Offset: 0x3C7764C VA: 0x3C7764C
	public void RefreshInGameTeammateStat() { }

	// RVA: 0x3C77240 Offset: 0x3C77240 VA: 0x3C77240
	public void SetReadyState(bool ready, bool leader, bool isNeedShowNoInLobbyTip = false) { }

	// RVA: 0x3C780A0 Offset: 0x3C780A0 VA: 0x3C780A0
	public void RefreshReadyState() { }

	// RVA: 0x3C78184 Offset: 0x3C78184 VA: 0x3C78184
	public void RefreshTeammateState() { }

	// RVA: 0x3C781EC Offset: 0x3C781EC VA: 0x3C781EC
	public void SetVoiceVisible(bool flag) { }

	// RVA: 0x3C78354 Offset: 0x3C78354 VA: 0x3C78354
	public void SetMuteVisible(bool flag) { }

	// RVA: 0x3C78450 Offset: 0x3C78450 VA: 0x3C78450
	private void OnMicBtnClick() { }

	// RVA: 0x3C79444 Offset: 0x3C79444 VA: 0x3C79444
	private void OnSpeackerBtnClick() { }

	// RVA: 0x3C79954 Offset: 0x3C79954 VA: 0x3C79954
	public void ShowHideMicPressedVFX(bool show) { }

	// RVA: 0x3C79A18 Offset: 0x3C79A18 VA: 0x3C79A18
	private void RefreshMicBtnPresssedState() { }

	// RVA: 0x3C76844 Offset: 0x3C76844 VA: 0x3C76844
	public void RefreshGameVoiceBtnView() { }

	// RVA: 0x3C78AB0 Offset: 0x3C78AB0 VA: 0x3C78AB0
	private bool ApplyCommsVoiceRestrictionView() { }

	// RVA: 0x3C7A104 Offset: 0x3C7A104 VA: 0x3C7A104
	private void BindVoiceRestrictionClickHandler() { }

	// RVA: 0x3C79EA0 Offset: 0x3C79EA0 VA: 0x3C79EA0
	private void BindDisconnectClickHandler() { }

	// RVA: 0x3C79D74 Offset: 0x3C79D74 VA: 0x3C79D74
	private void RefreshDisconnectedView() { }

	// RVA: 0x3C7A368 Offset: 0x3C7A368 VA: 0x3C7A368
	private void OnVoiceUnavailableClick() { }

	// RVA: 0x3C78DE4 Offset: 0x3C78DE4 VA: 0x3C78DE4
	private void OnCommonVoiceRestriction() { }

	// RVA: 0x3C7901C Offset: 0x3C7901C VA: 0x3C7901C
	private void OnDisconnectClick() { }

	// RVA: 0x3C78EC0 Offset: 0x3C78EC0 VA: 0x3C78EC0
	private void RefreshDisconnectState() { }

	// RVA: 0x3C7A3C8 Offset: 0x3C7A3C8 VA: 0x3C7A3C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C791A4 Offset: 0x3C791A4 VA: 0x3C791A4
	private void RefreshMicBanView() { }

	// RVA: 0x3C7A490 Offset: 0x3C7A490 VA: 0x3C7A490
	private void OnMicrophoneChanged(bool flag) { }

	[IDTag(1)]
	// RVA: 0x3C7A5C8 Offset: 0x3C7A5C8 VA: 0x3C7A5C8
	private void OnMicrophoneListenModeChange(int mode) { }

	[IDTag(0)]
	// RVA: 0x3C7A638 Offset: 0x3C7A638 VA: 0x3C7A638
	private void OnMicrophoneListenModeChange(int mode, bool closeVoicePanel) { }

	// RVA: 0x3C7A778 Offset: 0x3C7A778 VA: 0x3C7A778
	private void OnSpeakerListnModeChange(int mode) { }

	// RVA: 0x3C7A8B4 Offset: 0x3C7A8B4 VA: 0x3C7A8B4
	private void OnJoinedGameVoiceRoom() { }

	// RVA: 0x3C7A92C Offset: 0x3C7A92C VA: 0x3C7A92C
	private void OnLeavedGameVoiceRoom() { }

	// RVA: 0x3C7A9E0 Offset: 0x3C7A9E0 VA: 0x3C7A9E0
	public void SetFriendState(bool friend, UIBaseGroupMemberInfoController.InviteClickCallBack cb) { }

	// RVA: 0x3C75C3C Offset: 0x3C75C3C VA: 0x3C75C3C
	private void OnBtnCloseClick() { }

	// RVA: 0x3C7AAC0 Offset: 0x3C7AAC0 VA: 0x3C7AAC0
	private void OnInviteBtnClick() { }

	// RVA: 0x3C76F30 Offset: 0x3C76F30 VA: 0x3C76F30
	public void RefreshRankLimitBanner() { }

	// RVA: 0x3C7AB50 Offset: 0x3C7AB50 VA: 0x3C7AB50
	private void OnHighlightRankLimited() { }

	// RVA: 0x3C7ACE8 Offset: 0x3C7ACE8 VA: 0x3C7ACE8
	private void ScrollFinish() { }

	// RVA: 0x3C7AD54 Offset: 0x3C7AD54 VA: 0x3C7AD54
	public void ResetScroll() { }

	// RVA: 0x3C7B5A4 Offset: 0x3C7B5A4 VA: 0x3C7B5A4
	public void EnableInivte(bool enable) { }

	// RVA: 0x3C7B65C Offset: 0x3C7B65C VA: 0x3C7B65C
	private void ResetLadderScroll() { }

	// RVA: 0x3C7B864 Offset: 0x3C7B864 VA: 0x3C7B864
	public void RefreshLadderIcon() { }

	// RVA: 0x3C7C42C Offset: 0x3C7C42C VA: 0x3C7C42C
	public void RefreshWinStreakIcon() { }

	// RVA: 0x3C7CA04 Offset: 0x3C7CA04 VA: 0x3C7CA04
	public void RefreshCSPeakIcon() { }

	// RVA: 0x3C7CDA8 Offset: 0x3C7CDA8 VA: 0x3C7CDA8
	public void RefreshSeasonCertificationIcon() { }

	// RVA: 0x3C7D068 Offset: 0x3C7D068 VA: 0x3C7D068
	private void HideSeasonCertificationIcon() { }

	// RVA: 0x3C7B354 Offset: 0x3C7B354 VA: 0x3C7B354
	public void HandleSingleLadderIcon() { }

	// RVA: 0x3C7ADBC Offset: 0x3C7ADBC VA: 0x3C7ADBC
	public void SetNeedScrollGameObjects() { }

	// RVA: 0x3C7D144 Offset: 0x3C7D144 VA: 0x3C7D144
	public bool NeedScroll() { }

	// RVA: 0x3C7D1D4 Offset: 0x3C7D1D4 VA: 0x3C7D1D4
	public uint GetScrollCount() { }

	// RVA: 0x3C7D25C Offset: 0x3C7D25C VA: 0x3C7D25C
	public bool HasStreakScrollItem() { }

	// RVA: 0x3C7D2F8 Offset: 0x3C7D2F8 VA: 0x3C7D2F8
	private void OnRoomHangup() { }

	// RVA: 0x3C7D378 Offset: 0x3C7D378 VA: 0x3C7D378
	private void OnRoomHangupEnd() { }

	// RVA: 0x3C7D3F8 Offset: 0x3C7D3F8 VA: 0x3C7D3F8
	private void UpdateNickNameAndAlias() { }

	// RVA: 0x3C7D5AC Offset: 0x3C7D5AC VA: 0x3C7D5AC
	private void OnGoToCreditBtnClick() { }

	// RVA: 0x3C7D78C Offset: 0x3C7D78C VA: 0x3C7D78C Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C7D8DC Offset: 0x3C7D8DC VA: 0x3C7D8DC Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C764CC Offset: 0x3C764CC VA: 0x3C764CC
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3C7DC70 Offset: 0x3C7DC70 VA: 0x3C7DC70
	public void OnInTakePhotoState() { }

	// RVA: 0x3C7DD20 Offset: 0x3C7DD20 VA: 0x3C7DD20
	public void OnOutTakePhotoState() { }

	// RVA: 0x3C77F70 Offset: 0x3C77F70 VA: 0x3C77F70
	private void RequestMemberPresenceForInGameState() { }

	// RVA: 0x3C7DDD0 Offset: 0x3C7DDD0 VA: 0x3C7DDD0
	private void OnMixedGroupMemberPresenceNtf(MixedgroupMemberPresenceNtfContext ctx) { }

	// RVA: 0x3C77344 Offset: 0x3C77344 VA: 0x3C77344
	private void RefreshBRAntiAddictionIcon() { }

	// RVA: 0x3C7DFE4 Offset: 0x3C7DFE4 VA: 0x3C7DFE4
	private void SetMemberVoiceRestricted(bool restricted) { }

	// RVA: 0x3C7E0AC Offset: 0x3C7E0AC VA: 0x3C7E0AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C7E19C Offset: 0x3C7E19C VA: 0x3C7E19C
	private void <OnUIInit>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x3C7E234 Offset: 0x3C7E234 VA: 0x3C7E234
	private void <OnUIInit>b__35_1() { }

	[CompilerGenerated]
	// RVA: 0x3C7E2CC Offset: 0x3C7E2CC VA: 0x3C7E2CC
	private void <OnUIInit>b__35_2() { }

	[CompilerGenerated]
	// RVA: 0x3C7E2D0 Offset: 0x3C7E2D0 VA: 0x3C7E2D0
	private bool <RefreshInGameTeammateStat>b__42_0(FriendAccountInfo x) { }

	[CompilerGenerated]
	// RVA: 0x3C7E300 Offset: 0x3C7E300 VA: 0x3C7E300
	private void <OnMicBtnClick>b__48_0() { }

	[CompilerGenerated]
	// RVA: 0x3C7E32C Offset: 0x3C7E32C VA: 0x3C7E32C
	private void <RefreshRankLimitBanner>b__72_0() { }

	[CompilerGenerated]
	// RVA: 0x3C7E36C Offset: 0x3C7E36C VA: 0x3C7E36C
	private void <OnHighlightRankLimited>b__73_0() { }

	// RVA: 0x3C7E3AC Offset: 0x3C7E3AC VA: 0x3C7E3AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C7E3B4 Offset: 0x3C7E3B4 VA: 0x3C7E3B4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3C7E3BC Offset: 0x3C7E3BC VA: 0x3C7E3BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
