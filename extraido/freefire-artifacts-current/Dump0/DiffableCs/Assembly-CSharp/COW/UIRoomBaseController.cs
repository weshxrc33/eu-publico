// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIRoomBaseController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23291
{

	// Fields
	public bool IsCloseByRoomHangup; // 0x124
	private UIRoomTeamInfoController m_TeamInfoCtrl; // 0x128
	protected int ITEM_WIDTH; // 0x130
	private const int SOLO_ITEM_HEIGHT = 58;
	private const int DUO_ITEM_HEIGHT = 110;
	private const int QUAD_ITEM_HEIGHT = 214;
	private const int PENTA_ITEM_HEIGHT = 266;
	private const int HEXA_ITEM_HEIGHT = 315;
	private const int DUO_ITEM_HEIGHT_WITH_TEAMINFO = 140;
	private const int QUAD_ITEM_HEIGHT_WITH_TEAMINFO = 246;
	private const int PENTA_ITEM_HEIGHT_WITH_TEAMINFO = 298;
	private const int HEXA_ITEM_HEIGHT_WITH_TEAMINFO = 345;
	protected const int COOLDOWN_SECONDS = 35;
	protected int m_ItemHeight; // 0x134
	protected UICustomRoomView m_View; // 0x138
	protected UIModelCustomRoom m_Model; // 0x140
	protected RoomCreateRuleDataManager m_DataManager; // 0x148
	private CountDownConfig m_Config; // 0x150
	private bool m_FirstEnteringIdleStateChecked; // 0x158
	private UIModelChat m_ChatModel; // 0x160
	private Queue<UIRoomChatMessageItemController> m_RoomChatMessageItemList; // 0x168
	protected UIRoomCardListController m_RoomCardCtrl; // 0x170
	protected UIRoomHangupBtnController m_RoomHangupBtnCtrl; // 0x178
	protected UIInviteGroupBoxController m_GroupInvitationController; // 0x180
	protected UILobbyV2InviteGroupBoxController m_LobbyInviteCtrl; // 0x188
	protected UICustomRoomCountDownWindowController m_CountDownController; // 0x190
	protected List<UIRoomObserverItemController> m_SpectatorCtrls; // 0x198
	protected UIRoomBaseController.EGameSettingItemStyle m_GameSettingItemStyle; // 0x1A0
	private List<UIRoomGameSettingItemController> m_CustomRoomDropListItemList; // 0x1A8
	private bool m_UseNewChatStyle; // 0x1B0
	private int lastSeatIndex; // 0x1B4
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0x1B8
	protected bool IsMatchMakingMode; // 0x1C0
	protected bool m_IsRoomMatchMaking; // 0x1C1
	protected bool m_DisableCodeAndMatchMaking; // 0x1C2
	protected bool IsCountingDown; // 0x1C3
	private uint m_RemindDelayCall; // 0x1C4
	private SceneEditSlotInfo m_CurrentMapSlotInfo; // 0x1C8
	private UICustomRoomRankTeamBoardController m_ScoreBoardCtrl; // 0x1D0
	protected UGCSimpleDownloadTask m_ResDownloadTask; // 0x1D8
	private bool m_IsSmallSizeResAutoDownloadStarted; // 0x1E0
	private GameObject m_RemindPlayShot; // 0x1E8
	private Coroutine m_CoroutineUpdateGameSetting; // 0x1F0
	private Coroutine m_RefreshPlayerListCoroutine; // 0x1F8
	private UICountDownController m_SlienceCDCtrl; // 0x200
	protected EPanelBGType m_CurrentShowType; // 0x208
	private bool m_NeedTeamVoice; // 0x20C
	private int m_lastRoomId; // 0x210
	private bool FirstFitScrollView; // 0x214

	// Methods

	// RVA: 0x3EDF7F8 Offset: 0x3EDF7F8 VA: 0x3EDF7F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EDF8A4 Offset: 0x3EDF8A4 VA: 0x3EDF8A4
	protected bool IsSocialRoomMode() { }

	// RVA: 0x3EDF964 Offset: 0x3EDF964 VA: 0x3EDF964 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EE3600 Offset: 0x3EE3600 VA: 0x3EE3600
	private void RefreshMicBtnPresssedState() { }

	// RVA: 0x3EE3944 Offset: 0x3EE3944 VA: 0x3EE3944 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3EE3A04 Offset: 0x3EE3A04 VA: 0x3EE3A04 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3EE4E7C Offset: 0x3EE4E7C VA: 0x3EE4E7C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3EE5134 Offset: 0x3EE5134 VA: 0x3EE5134
	public void ShowHideMicPressedVFX(bool show) { }

	[IteratorStateMachine]
	// RVA: 0x3EE3158 Offset: 0x3EE3158 VA: 0x3EE3158
	private IEnumerator CheckReconnectPop() { }

	// RVA: 0x3EE51F8 Offset: 0x3EE51F8 VA: 0x3EE51F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3EE52B8 Offset: 0x3EE52B8 VA: 0x3EE52B8
	public static void LeaveCustomRoomVoice() { }

	// RVA: 0x3EE2288 Offset: 0x3EE2288 VA: 0x3EE2288
	private void InitCasualRoomAdvSettingUI() { }

	// RVA: 0x3EE56F0 Offset: 0x3EE56F0 VA: 0x3EE56F0
	private void RefreshScoreBoardSetting() { }

	// RVA: 0x3EE5CFC Offset: 0x3EE5CFC VA: 0x3EE5CFC
	private void OnShowLeftInfoBtnClick() { }

	// RVA: 0x3EE5E30 Offset: 0x3EE5E30 VA: 0x3EE5E30
	private void OnScoreBoardBtnClick() { }

	// RVA: 0x3EE603C Offset: 0x3EE603C VA: 0x3EE603C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EE5504 Offset: 0x3EE5504 VA: 0x3EE5504
	private static void RecordVoiceTime() { }

	// RVA: 0x3EE1EF8 Offset: 0x3EE1EF8 VA: 0x3EE1EF8
	private void ResetScrollViewWidth() { }

	// RVA: 0x3EE62F4 Offset: 0x3EE62F4 VA: 0x3EE62F4
	private void CancelRemindDelayCall() { }

	// RVA: 0x3EE63B0 Offset: 0x3EE63B0 VA: 0x3EE63B0
	private bool IsSwitchSeat(RoomInfo info) { }

	// RVA: 0x3EE6554 Offset: 0x3EE6554 VA: 0x3EE6554 Slot: 81
	protected virtual void RefreshRoomStatus() { }

	// RVA: 0x3EE6644 Offset: 0x3EE6644 VA: 0x3EE6644 Slot: 82
	protected virtual void RefreshUIData(bool mapModeChanged) { }

	[IteratorStateMachine]
	// RVA: 0x3EE8ECC Offset: 0x3EE8ECC VA: 0x3EE8ECC
	private IEnumerator RefreshPlayerList(List<RoomGroupInfo> currentGroups) { }

	[IteratorStateMachine]
	// RVA: 0x3EE9550 Offset: 0x3EE9550 VA: 0x3EE9550
	private IEnumerator StartUpdateGameSetting() { }

	// RVA: 0x3EE7DD0 Offset: 0x3EE7DD0 VA: 0x3EE7DD0
	private void RefreshTeamInfoBtn() { }

	// RVA: 0x3EE89F0 Offset: 0x3EE89F0 VA: 0x3EE89F0
	private void RefreshOberserverList(List<RoomPlayerInfo> spectatorData, bool resetPosition = false) { }

	// RVA: 0x3EE9604 Offset: 0x3EE9604 VA: 0x3EE9604 Slot: 83
	protected virtual List<UIRoomBaseController.RoomGameSettingData> PrepareGameSettingData() { }

	// RVA: 0x3EE9664 Offset: 0x3EE9664 VA: 0x3EE9664 Slot: 84
	protected virtual void UpdateGameSetting(List<UIRoomBaseController.RoomGameSettingData> gameSettingDataList) { }

	// RVA: 0x3EE9188 Offset: 0x3EE9188 VA: 0x3EE9188
	private void RefreshLoadout() { }

	// RVA: 0x3EE86B8 Offset: 0x3EE86B8 VA: 0x3EE86B8
	private void RefreshReadyBtn() { }

	// RVA: 0x3EE9A70 Offset: 0x3EE9A70 VA: 0x3EE9A70
	private void OptionalDownloadStateChange() { }

	// RVA: 0x3EE9BDC Offset: 0x3EE9BDC VA: 0x3EE9BDC
	private void OnResDownloaderClick(uint mapConfigId) { }

	// RVA: 0x3EE9CAC Offset: 0x3EE9CAC VA: 0x3EE9CAC
	private void OnUGCResDownloaderClick() { }

	// RVA: 0x3EE3E84 Offset: 0x3EE3E84 VA: 0x3EE3E84
	private void RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x3EE880C Offset: 0x3EE880C VA: 0x3EE880C
	private void RefreshWaiting() { }

	// RVA: 0x3EE9D44 Offset: 0x3EE9D44 VA: 0x3EE9D44
	private void OnCustomVoiceRoomChange(int value) { }

	// RVA: 0x3EE9E6C Offset: 0x3EE9E6C VA: 0x3EE9E6C
	private void VoiceTeamStart() { }

	// RVA: 0x3EE9FC0 Offset: 0x3EE9FC0 VA: 0x3EE9FC0
	private void VoiceRoomStart() { }

	// RVA: 0x3EEA114 Offset: 0x3EEA114 VA: 0x3EEA114
	private void OnTeamChange() { }

	// RVA: 0x3EE2680 Offset: 0x3EE2680 VA: 0x3EE2680
	private void RefreshChatStyle(bool shouldLeave = false) { }

	// RVA: 0x3EEA334 Offset: 0x3EEA334 VA: 0x3EEA334
	private void RefreshSilenceView() { }

	// RVA: 0x3EE825C Offset: 0x3EE825C VA: 0x3EE825C
	private void StartBtnCountDown() { }

	// RVA: 0x3EEA7FC Offset: 0x3EEA7FC VA: 0x3EEA7FC
	private void OnCountDownStarted() { }

	// RVA: 0x3EE80B0 Offset: 0x3EE80B0 VA: 0x3EE80B0
	private void OnCountDownFinished() { }

	// RVA: 0x3EE8FA4 Offset: 0x3EE8FA4 VA: 0x3EE8FA4
	protected void RefreshSystemHint() { }

	// RVA: 0x3EE302C Offset: 0x3EE302C VA: 0x3EE302C
	private void SetNoMessageActive(bool show) { }

	// RVA: 0x3EEA880 Offset: 0x3EEA880 VA: 0x3EEA880
	private bool IsUSComplianceChatRestricted() { }

	// RVA: 0x3EEA8F0 Offset: 0x3EEA8F0 VA: 0x3EEA8F0
	private bool IsAntiAddictionChatRestricted() { }

	// RVA: 0x3EE2DDC Offset: 0x3EE2DDC VA: 0x3EE2DDC
	private void RefreshAntiAddictionChatRestriction() { }

	// RVA: 0x3EEAA78 Offset: 0x3EEAA78 VA: 0x3EEAA78
	private void RefreshLatestMessage() { }

	// RVA: 0x3EE2B98 Offset: 0x3EE2B98 VA: 0x3EE2B98
	private void TryPostRoomWinRateChatMessage() { }

	// RVA: 0x3EE2CEC Offset: 0x3EE2CEC VA: 0x3EE2CEC
	private void TryPostPreReleaseRoomTips() { }

	[IteratorStateMachine]
	// RVA: 0x3EEAEC8 Offset: 0x3EEAEC8 VA: 0x3EEAEC8
	private IEnumerator RefreshChatScrollView(float value) { }

	// RVA: 0x3EEAF94 Offset: 0x3EEAF94 VA: 0x3EEAF94 Slot: 85
	protected virtual void InitItemWidthAndHeight() { }

	// RVA: 0x3EEB0EC Offset: 0x3EEB0EC VA: 0x3EEB0EC
	protected void SetGameSettingItemStyle(UIRoomBaseController.EGameSettingItemStyle style) { }

	// RVA: 0x3EEB198 Offset: 0x3EEB198 VA: 0x3EEB198 Slot: 86
	protected virtual void RefreshRoomCard() { }

	// RVA: 0x3EE23AC Offset: 0x3EE23AC VA: 0x3EE23AC
	protected bool IsCreater() { }

	// RVA: 0x3EE2414 Offset: 0x3EE2414 VA: 0x3EE2414
	private bool IsShowReadBtn() { }

	// RVA: 0x3EE247C Offset: 0x3EE247C VA: 0x3EE247C
	private bool IsShowRemindBtn() { }

	// RVA: 0x3EE2510 Offset: 0x3EE2510 VA: 0x3EE2510
	private bool IsShowLookOverBtn() { }

	//  Slot: 87
	protected abstract bool IsShowInviteBtn();

	//  Slot: 88
	protected abstract bool IsShowOB();

	//  Slot: 89
	protected abstract bool IsShowToggleDisplayTypeBtn();

	//  Slot: 90
	protected abstract bool IsShowInfoPanelOpenBtn();

	//  Slot: 91
	protected abstract bool IsShowLoadOut();

	//  Slot: 92
	protected abstract EInventory.ItemSubType RoomCardType();

	// RVA: 0x3EEB418 Offset: 0x3EEB418 VA: 0x3EEB418
	protected void OnBtnGameStart() { }

	// RVA: 0x3EEB5A4 Offset: 0x3EEB5A4 VA: 0x3EEB5A4 Slot: 93
	public virtual bool IsFreeToStartRoom() { }

	// RVA: 0x3EEB600 Offset: 0x3EEB600 VA: 0x3EEB600 Slot: 94
	protected virtual void StartRoom() { }

	// RVA: 0x3EEBE6C Offset: 0x3EEBE6C VA: 0x3EEBE6C Slot: 95
	protected virtual void MatchMaking() { }

	//  Slot: 96
	protected abstract string GetCurrentGameStartInfo();

	//  Slot: 97
	protected abstract void OnBtnGameStartCallBack();

	// RVA: 0x3EEBEC8 Offset: 0x3EEBEC8 VA: 0x3EEBEC8 Slot: 98
	protected virtual void OnBtnMatchMakingCallBack() { }

	// RVA: 0x3EEBF24 Offset: 0x3EEBF24 VA: 0x3EEBF24
	private void OnBtnGameReady() { }

	// RVA: 0x3EEBFA4 Offset: 0x3EEBFA4 VA: 0x3EEBFA4
	private void OnBtnRemind() { }

	// RVA: 0x3EEC268 Offset: 0x3EEC268 VA: 0x3EEC268
	private void OnBtnInvite() { }

	//  Slot: 99
	protected abstract void OnBtnCustomize();

	// RVA: 0x3EEC788 Offset: 0x3EEC788 VA: 0x3EEC788
	protected void OnOBShowBtnClick() { }

	// RVA: 0x3EEC844 Offset: 0x3EEC844 VA: 0x3EEC844
	private void OnOBHideBtnClick() { }

	// RVA: 0x3EEC8E0 Offset: 0x3EEC8E0 VA: 0x3EEC8E0 Slot: 100
	protected virtual void OnInfoPanelOpenClick() { }

	// RVA: 0x3EECC14 Offset: 0x3EECC14 VA: 0x3EECC14 Slot: 101
	protected virtual void OnInfoPanelCloseClick() { }

	// RVA: 0x3EED090 Offset: 0x3EED090 VA: 0x3EED090
	private void OnChatBtnClick() { }

	// RVA: 0x3EED16C Offset: 0x3EED16C VA: 0x3EED16C
	private void OnRecruitBtnClick() { }

	// RVA: 0x3EED298 Offset: 0x3EED298 VA: 0x3EED298
	private void OnCopyIDBtnClick() { }

	// RVA: 0x3EED45C Offset: 0x3EED45C VA: 0x3EED45C
	private void OnRoomQRCodeBtnClick() { }

	// RVA: 0x3EED6E4 Offset: 0x3EED6E4 VA: 0x3EED6E4
	private void OnRemindSuccess() { }

	// RVA: 0x3EED82C Offset: 0x3EED82C VA: 0x3EED82C
	private void OnGetRemind(int remindTypeValue) { }

	// RVA: 0x3EE4F08 Offset: 0x3EE4F08 VA: 0x3EE4F08
	private void StopRemindAnim() { }

	// RVA: 0x3EED9E0 Offset: 0x3EED9E0 VA: 0x3EED9E0
	private void OnDisplayTypeBtnChange() { }

	// RVA: 0x3EE2580 Offset: 0x3EE2580 VA: 0x3EE2580
	private void RefreshDisplayTypeLabel() { }

	// RVA: 0x3EEDBFC Offset: 0x3EEDBFC VA: 0x3EEDBFC
	private void RefreshGameVoiceBtnView() { }

	// RVA: 0x3EEDDBC Offset: 0x3EEDDBC VA: 0x3EEDDBC
	private void OnRoomCreditVoicePlayerJoined(string accountId) { }

	// RVA: 0x3EEDE84 Offset: 0x3EEDE84 VA: 0x3EEDE84
	private void OnVoiceJoinRoom() { }

	// RVA: 0x3EEE0B4 Offset: 0x3EEE0B4 VA: 0x3EEE0B4
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x3EE9210 Offset: 0x3EE9210 VA: 0x3EE9210
	protected void UpdateInfoPanelBG(EPanelBGType panelBGType) { }

	// RVA: 0x3EEE494 Offset: 0x3EEE494 VA: 0x3EEE494
	private void OnBackBtnClick() { }

	// RVA: 0x3EEE564 Offset: 0x3EEE564 VA: 0x3EEE564
	protected void LockPlayerActionInCD() { }

	// RVA: 0x3EEE720 Offset: 0x3EEE720 VA: 0x3EEE720
	protected void CancelWorkshopStartForVersionUpdate() { }

	// RVA: 0x3EEE928 Offset: 0x3EEE928 VA: 0x3EEE928
	protected void OnCountDownStart(uint id) { }

	// RVA: 0x3EEEBC4 Offset: 0x3EEEBC4 VA: 0x3EEEBC4 Slot: 102
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3EEEE50 Offset: 0x3EEEE50 VA: 0x3EEEE50 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3EEEEC0 Offset: 0x3EEEEC0 VA: 0x3EEEEC0
	private void OnSelectedChanged() { }

	// RVA: 0x3EEEFA4 Offset: 0x3EEEFA4 VA: 0x3EEEFA4 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3EEFD70 Offset: 0x3EEFD70 VA: 0x3EEFD70 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3EE8438 Offset: 0x3EE8438 VA: 0x3EE8438
	protected void OnMatchMakingStatechange() { }

	// RVA: 0x3EEFF84 Offset: 0x3EEFF84 VA: 0x3EEFF84 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x3EEF7BC Offset: 0x3EEF7BC VA: 0x3EEF7BC
	public void ChangeRoomSettingAutoSendMessgae(object msg) { }

	// RVA: 0x3EF055C Offset: 0x3EF055C VA: 0x3EF055C
	public void ChangeCustomParamsAutoSendMessage(string msg) { }

	// RVA: 0x3EE31F8 Offset: 0x3EE31F8 VA: 0x3EE31F8
	private void RefreshNormalVoiceBtn() { }

	// RVA: 0x3EF0778 Offset: 0x3EF0778 VA: 0x3EF0778
	public void ShowNormalVoiceBtn(bool show) { }

	// RVA: 0x3EF0870 Offset: 0x3EF0870 VA: 0x3EF0870
	public void ShowNormalVoiceInfoBtn(bool show) { }

	// RVA: 0x3EF0DE0 Offset: 0x3EF0DE0 VA: 0x3EF0DE0
	private void OnSpeakerChange(int value) { }

	// RVA: 0x3EF0994 Offset: 0x3EF0994 VA: 0x3EF0994
	private void RefreshNormalGameVoiceBtnView() { }

	// RVA: 0x3EEFD00 Offset: 0x3EEFD00 VA: 0x3EEFD00
	public bool IsNormalVoiceBtnShow() { }

	// RVA: 0x3EEDF98 Offset: 0x3EEDF98 VA: 0x3EEDF98
	private void OnNormalVoiceJoinRoom(object[] data) { }

	// RVA: 0x3EEE1A4 Offset: 0x3EEE1A4 VA: 0x3EEE1A4
	private void OnNormalMicrophoneChanged(object[] data) { }

	// RVA: 0x3EF0F7C Offset: 0x3EF0F7C VA: 0x3EF0F7C
	private void OnNormalSpeackerBtnClick() { }

	// RVA: 0x3EF130C Offset: 0x3EF130C VA: 0x3EF130C
	private void OnNormalMicBtnClick() { }

	// RVA: 0x3EF15F8 Offset: 0x3EF15F8 VA: 0x3EF15F8
	private void TryRefreshNormalSpeaker() { }

	// RVA: 0x3EE32D4 Offset: 0x3EE32D4 VA: 0x3EE32D4
	public void ShowNormalTeamVoiceGuide() { }

	// RVA: 0x3EF1774 Offset: 0x3EF1774 VA: 0x3EF1774
	private void OnTeamInfoBtnClick() { }

	// RVA: 0x3EE4B60 Offset: 0x3EE4B60 VA: 0x3EE4B60
	private void RefreshReapeatActiveSkillShow(Dictionary<ulong, HashSet<ulong>> accountIDs) { }

	// RVA: 0x3EF1AB4 Offset: 0x3EF1AB4 VA: 0x3EF1AB4
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3EF1BBC Offset: 0x3EF1BBC VA: 0x3EF1BBC
	private void <OnUIInit>b__50_0(bool isPress) { }

	[CompilerGenerated]
	// RVA: 0x3EF1D60 Offset: 0x3EF1D60 VA: 0x3EF1D60
	private void <RefreshSilenceView>b__90_0() { }

	[CompilerGenerated]
	// RVA: 0x3EF1D64 Offset: 0x3EF1D64 VA: 0x3EF1D64
	private void <OnBtnRemind>b__125_0() { }

	[CompilerGenerated]
	// RVA: 0x3EF1D88 Offset: 0x3EF1D88 VA: 0x3EF1D88
	private void <OnNormalMicBtnClick>b__168_0() { }

	// RVA: 0x3EF2024 Offset: 0x3EF2024 VA: 0x3EF2024
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EF202C Offset: 0x3EF202C VA: 0x3EF202C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3EF2034 Offset: 0x3EF2034 VA: 0x3EF2034
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3EF203C Offset: 0x3EF203C VA: 0x3EF203C
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x3EF2044 Offset: 0x3EF2044 VA: 0x3EF2044
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3EF204C Offset: 0x3EF204C VA: 0x3EF204C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3EF2054 Offset: 0x3EF2054 VA: 0x3EF2054
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum EGameSettingItemStyle // TypeDefIndex: 23281
{

	// Fields
	public int value__; // 0x0
	public const UIRoomBaseController.EGameSettingItemStyle Short = 0;
	public const UIRoomBaseController.EGameSettingItemStyle Long = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RoomGameSettingData // TypeDefIndex: 23282
{

	// Fields
	public UIModelCustomRoom.ECustomRoomGameSetting SettingEnum; // 0x10
	public string TitleKey; // 0x18
	public string Title; // 0x20
	public string Text; // 0x28
	public bool PredictToolEnable; // 0x30
	public bool PredictToolDisable; // 0x31
	public bool TrapEnable; // 0x32
	public bool TrapDisable; // 0x33
	public bool IsDefault; // 0x34

	// Methods

	// RVA: 0x3EF7F14 Offset: 0x3EF7F14 VA: 0x3EF7F14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23283
{

	// Fields
	public static readonly UIRoomBaseController.<>c <>9; // 0x0
	public static Comparison<RoomPlayerInfo> <>9__73_0; // 0x8
	public static Action<string> <>9__119_0; // 0x10

	// Methods

	// RVA: 0x3EF7F24 Offset: 0x3EF7F24 VA: 0x3EF7F24
	private static void .cctor() { }

	// RVA: 0x3EF7F88 Offset: 0x3EF7F88 VA: 0x3EF7F88
	public void .ctor() { }

	// RVA: 0x3EF7F90 Offset: 0x3EF7F90 VA: 0x3EF7F90
	internal int <RefreshOberserverList>b__73_0(RoomPlayerInfo a, RoomPlayerInfo b) { }

	// RVA: 0x3EF7FBC Offset: 0x3EF7FBC VA: 0x3EF7FBC
	internal void <StartRoom>b__119_0(string s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass156_0 // TypeDefIndex: 23284
{

	// Fields
	public UIRoomBaseController <>4__this; // 0x10
	public UIPopupMessageBoxController quitDialog; // 0x18

	// Methods

	// RVA: 0x3EF8108 Offset: 0x3EF8108 VA: 0x3EF8108
	public void .ctor() { }

	// RVA: 0x3EF8110 Offset: 0x3EF8110 VA: 0x3EF8110
	internal void <OverwriteBackButtonLogic>b__0() { }

	// RVA: 0x3EF8230 Offset: 0x3EF8230 VA: 0x3EF8230
	internal void <OverwriteBackButtonLogic>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 23285
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x3EF823C Offset: 0x3EF823C VA: 0x3EF823C
	public void .ctor() { }

	// RVA: 0x3EF8244 Offset: 0x3EF8244 VA: 0x3EF8244
	internal bool <IsSwitchSeat>b__0(RoomGroupInfo data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 23286
{

	// Fields
	public UIRoomBaseController <>4__this; // 0x10
	public uint mapConfigID; // 0x18

	// Methods

	// RVA: 0x3EF8268 Offset: 0x3EF8268 VA: 0x3EF8268
	public void .ctor() { }

	// RVA: 0x3EF8270 Offset: 0x3EF8270 VA: 0x3EF8270
	internal void <RefreshOptionalMapResDownloader>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CheckReconnectPop>d__56 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23287
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3EF8294 Offset: 0x3EF8294 VA: 0x3EF8294
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3EF82C0 Offset: 0x3EF82C0 VA: 0x3EF82C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3EF82C4 Offset: 0x3EF82C4 VA: 0x3EF82C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3EF83D8 Offset: 0x3EF83D8 VA: 0x3EF83D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3EF83E0 Offset: 0x3EF83E0 VA: 0x3EF83E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3EF8420 Offset: 0x3EF8420 VA: 0x3EF8420 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshChatScrollView>d__103 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23288
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRoomBaseController <>4__this; // 0x20
	public float value; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3EF8428 Offset: 0x3EF8428 VA: 0x3EF8428
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3EF8454 Offset: 0x3EF8454 VA: 0x3EF8454 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3EF8458 Offset: 0x3EF8458 VA: 0x3EF8458 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3EF85D8 Offset: 0x3EF85D8 VA: 0x3EF85D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3EF85E0 Offset: 0x3EF85E0 VA: 0x3EF85E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3EF8620 Offset: 0x3EF8620 VA: 0x3EF8620 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshPlayerList>d__70 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23289
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRoomBaseController <>4__this; // 0x20
	public List<RoomGroupInfo> currentGroups; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3EF8628 Offset: 0x3EF8628 VA: 0x3EF8628
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3EF8654 Offset: 0x3EF8654 VA: 0x3EF8654 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3EF8658 Offset: 0x3EF8658 VA: 0x3EF8658 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3EF87C8 Offset: 0x3EF87C8 VA: 0x3EF87C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3EF87D0 Offset: 0x3EF87D0 VA: 0x3EF87D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3EF8810 Offset: 0x3EF8810 VA: 0x3EF8810 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartUpdateGameSetting>d__71 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23290
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRoomBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3EF8818 Offset: 0x3EF8818 VA: 0x3EF8818
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3EF8844 Offset: 0x3EF8844 VA: 0x3EF8844 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3EF8848 Offset: 0x3EF8848 VA: 0x3EF8848 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3EF891C Offset: 0x3EF891C VA: 0x3EF891C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3EF8924 Offset: 0x3EF8924 VA: 0x3EF8924 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3EF8964 Offset: 0x3EF8964 VA: 0x3EF8964 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
