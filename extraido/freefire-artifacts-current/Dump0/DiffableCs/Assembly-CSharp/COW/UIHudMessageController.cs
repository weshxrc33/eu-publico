// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMessageController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21684
{

	// Fields
	private static readonly int[] m_MicPermissions; // 0x0
	private UIHudMessageView m_View; // 0xB0
	private UIModelTeamReserve m_ModelTeamReserve; // 0xB8
	private UIModelChat m_ModelChat; // 0xC0
	private UIModelMatch m_ModelMatch; // 0xC8
	private UIModelInGameChat m_ModelInGameChat; // 0xD0
	private List<UIHudQuickChatItemController> m_QuickChatItemList; // 0xD8
	private List<StickerSpriteView> m_StickerItemList; // 0xE0
	private UILeaderBoardTitleCommonController m_LeaderBoardTitleCtrl; // 0xE8
	private UIClickMask m_ClickMask; // 0xF0
	public const int WIDGET_WIDTH = 276;
	public const int WIDGET_HEIGHT = 376;
	private UIModelQuickMessage m_QuickMsgModel; // 0xF8
	private bool m_ShowedServerData; // 0x100
	private bool m_ShowedDefaultData; // 0x101
	private TouchScreenKeyboard m_CurKeyBoard; // 0x108
	private string m_CachedText; // 0x110
	private int m_characterLimit; // 0x118
	private UIHudMessageController.EKeyboardSource m_KeyboardSource; // 0x11C
	private List<HistoryMessageItemData> m_HistoryMessageList; // 0x120
	private List<ForbidQuickChatView> m_TeammatesViewMap; // 0x128
	private List<MatchTeam.FFHIKBLJNPL> m_TeamCache; // 0x130
	private bool m_IsAllMute; // 0x138
	private ulong m_MatchID; // 0x140

	// Methods

	// RVA: 0x37011D0 Offset: 0x37011D0 VA: 0x37011D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x370127C Offset: 0x370127C VA: 0x370127C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37029A8 Offset: 0x37029A8 VA: 0x37029A8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3702A94 Offset: 0x3702A94 VA: 0x3702A94 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3702DF0 Offset: 0x3702DF0 VA: 0x3702DF0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3703820 Offset: 0x3703820 VA: 0x3703820
	private void Update() { }

	// RVA: 0x3703DE8 Offset: 0x3703DE8 VA: 0x3703DE8
	private bool TrySendMsgToSocialChannel(string msg) { }

	// RVA: 0x37040E8 Offset: 0x37040E8 VA: 0x37040E8
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3704470 Offset: 0x3704470 VA: 0x3704470
	private void OnPlayerRevive() { }

	// RVA: 0x37044D4 Offset: 0x37044D4 VA: 0x37044D4
	private void OnPlayerDead() { }

	// RVA: 0x3704538 Offset: 0x3704538 VA: 0x3704538
	private void OnTabToggleSelect(UIToggleButton button) { }

	// RVA: 0x3706148 Offset: 0x3706148 VA: 0x3706148
	public void AddClickMaskRange(UIWidget widget) { }

	// RVA: 0x3706240 Offset: 0x3706240 VA: 0x3706240
	private void OnNewMessageReceived() { }

	// RVA: 0x370637C Offset: 0x370637C VA: 0x370637C
	private void OnQuickChatSoundBlockClick() { }

	// RVA: 0x37064C8 Offset: 0x37064C8 VA: 0x37064C8
	private void OnSocialInviteBlockClick() { }

	// RVA: 0x37065E4 Offset: 0x37065E4 VA: 0x37065E4
	private void OnStickerItemClick(UiChatStickerSpriteClickContext ctx) { }

	// RVA: 0x3706954 Offset: 0x3706954 VA: 0x3706954
	private void OnSendClick() { }

	// RVA: 0x3703BB4 Offset: 0x3703BB4 VA: 0x3703BB4
	private string Validate(string val) { }

	// RVA: 0x3703F68 Offset: 0x3703F68 VA: 0x3703F68
	private void StartMsgCDCheck() { }

	// RVA: 0x370407C Offset: 0x370407C VA: 0x370407C
	private void StartTextChatCDCheck() { }

	// RVA: 0x3706AF4 Offset: 0x3706AF4 VA: 0x3706AF4
	private bool OnEscapeClick() { }

	// RVA: 0x3706B90 Offset: 0x3706B90 VA: 0x3706B90 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x37073EC Offset: 0x37073EC VA: 0x37073EC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x37074D4 Offset: 0x37074D4 VA: 0x37074D4 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x3701D60 Offset: 0x3701D60 VA: 0x3701D60
	private void InitView() { }

	// RVA: 0x3702FF4 Offset: 0x3702FF4 VA: 0x3702FF4
	private void SetToggleView() { }

	// RVA: 0x3707F54 Offset: 0x3707F54 VA: 0x3707F54
	private void InitSocialInviteBlockToggle() { }

	// RVA: 0x3703340 Offset: 0x3703340 VA: 0x3703340
	private void RefreshMsgList() { }

	// RVA: 0x3704154 Offset: 0x3704154 VA: 0x3704154
	private void RefreshQuickChatList(bool isDead = true) { }

	// RVA: 0x370942C Offset: 0x370942C VA: 0x370942C
	private void SetQuickChatList() { }

	// RVA: 0x37080D4 Offset: 0x37080D4 VA: 0x37080D4
	private void InitForbidView() { }

	// RVA: 0x3702D38 Offset: 0x3702D38 VA: 0x3702D38
	private void OnForbidViewDestroy() { }

	// RVA: 0x3706E2C Offset: 0x3706E2C VA: 0x3706E2C
	private void RefreshForbidView() { }

	// RVA: 0x3709920 Offset: 0x3709920 VA: 0x3709920
	private int CompareToTeamIndex(MatchTeam.FFHIKBLJNPL a, MatchTeam.FFHIKBLJNPL b) { }

	// RVA: 0x37099B8 Offset: 0x37099B8 VA: 0x37099B8
	private void OnAllMuteBtnClick() { }

	// RVA: 0x3709B74 Offset: 0x3709B74 VA: 0x3709B74
	private void SaveMatchID() { }

	// RVA: 0x37097BC Offset: 0x37097BC VA: 0x37097BC
	private void CheckAllBtnMute() { }

	// RVA: 0x3709C78 Offset: 0x3709C78 VA: 0x3709C78
	private void SetAllMuteBtnState(bool isAllBtnMute) { }

	// RVA: 0x37047F8 Offset: 0x37047F8 VA: 0x37047F8
	private void OnForbidToggleSelect(UIToggleButton toggleButton) { }

	// RVA: 0x370880C Offset: 0x370880C VA: 0x370880C
	private void InitLeaderboardTitleContent() { }

	// RVA: 0x3703494 Offset: 0x3703494 VA: 0x3703494
	private void RefreshShowLeaderboardTitleToggle() { }

	// RVA: 0x3709D5C Offset: 0x3709D5C VA: 0x3709D5C
	private void OnLeaderboardTitleClick() { }

	// RVA: 0x37036B4 Offset: 0x37036B4 VA: 0x37036B4
	private void AutoSelectLeaderboardTitleToggleCauseFirstClick() { }

	// RVA: 0x3709F30 Offset: 0x3709F30 VA: 0x3709F30
	private void OnTextChatBtnClick() { }

	// RVA: 0x370A1B8 Offset: 0x370A1B8 VA: 0x370A1B8
	private void TryShowTeammateCommunicationRestrictionHint() { }

	// RVA: 0x370A2E0 Offset: 0x370A2E0 VA: 0x370A2E0
	private void OnVoiceToTextBtnClick() { }

	// RVA: 0x370A488 Offset: 0x370A488 VA: 0x370A488
	private void OpenVoiceToTextUI() { }

	// RVA: 0x3707D78 Offset: 0x3707D78 VA: 0x3707D78
	private void InitSocialInviteUITable2Template() { }

	// RVA: 0x3708BDC Offset: 0x3708BDC VA: 0x3708BDC
	private bool ShowReservationToggle() { }

	// RVA: 0x3709040 Offset: 0x3709040 VA: 0x3709040
	private bool ShowTeamInviteToggle() { }

	// RVA: 0x37091AC Offset: 0x37091AC VA: 0x37091AC
	private bool IsExistTeamInvite() { }

	// RVA: 0x3708D0C Offset: 0x3708D0C VA: 0x3708D0C
	private bool ShowFriendInviteToggle() { }

	// RVA: 0x3708F58 Offset: 0x3708F58 VA: 0x3708F58
	private bool IsExistFriendInvite() { }

	// RVA: 0x370796C Offset: 0x370796C VA: 0x370796C
	private bool ShowForbidToggle() { }

	// RVA: 0x37078C4 Offset: 0x37078C4 VA: 0x37078C4
	private bool ShowStickerToggle() { }

	// RVA: 0x37077FC Offset: 0x37077FC VA: 0x37077FC
	private bool ShowQuickChatToggle() { }

	// RVA: 0x3707A5C Offset: 0x3707A5C VA: 0x3707A5C
	private bool ShowHistoryMessageToggle() { }

	// RVA: 0x3707B4C Offset: 0x3707B4C VA: 0x3707B4C
	private bool ShowSocialInviteToggle() { }

	// RVA: 0x370A57C Offset: 0x370A57C VA: 0x370A57C
	private bool ShowMixGroupToggle() { }

	// RVA: 0x37092FC Offset: 0x37092FC VA: 0x37092FC
	private bool IsSocialInviteRedDotShow() { }

	// RVA: 0x3707BE0 Offset: 0x3707BE0 VA: 0x3707BE0
	private bool ShowTextChatBtn() { }

	// RVA: 0x3707CAC Offset: 0x3707CAC VA: 0x3707CAC
	private bool ShowVoiceToTextBtn() { }

	// RVA: 0x37076CC Offset: 0x37076CC VA: 0x37076CC
	private bool ShowTrainingModeMessageContent() { }

	// RVA: 0x3704FD4 Offset: 0x3704FD4 VA: 0x3704FD4
	public void RefreshSocialInviteList() { }

	// RVA: 0x370A854 Offset: 0x370A854 VA: 0x370A854
	private UIModelTeamReserve.EReserveReplyStatus GetMixGroupReplyStatus(object data) { }

	// RVA: 0x370A978 Offset: 0x370A978 VA: 0x370A978
	private int GetMixGroupItemPriority(object data) { }

	// RVA: 0x370AB54 Offset: 0x370AB54 VA: 0x370AB54
	private int GetMixGroupInviteStatusPriority(UIModelTeamReserve.EReserveReplyStatus status) { }

	// RVA: 0x370AAEC Offset: 0x370AAEC VA: 0x370AAEC
	private int GetMixGroupJoinStatusPriority(UIModelTeamReserve.EReserveReplyStatus status) { }

	// RVA: 0x370A778 Offset: 0x370A778 VA: 0x370A778
	private Vector2 GetSocialInviteItemSize(UIHudMessageController.SocialInviteType type) { }

	// RVA: 0x370492C Offset: 0x370492C VA: 0x370492C
	public void RefreshHistoryMessageEasyList() { }

	// RVA: 0x370AC14 Offset: 0x370AC14 VA: 0x370AC14
	public void .ctor() { }

	// RVA: 0x370AE34 Offset: 0x370AE34 VA: 0x370AE34
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x370AEC0 Offset: 0x370AEC0 VA: 0x370AEC0
	private void <OnVoiceToTextBtnClick>b__73_0(Dictionary<int, bool> results) { }

	[CompilerGenerated]
	// RVA: 0x370AFF0 Offset: 0x370AFF0 VA: 0x370AFF0
	private UITable2.IUITable2Item <InitSocialInviteUITable2Template>b__75_0() { }

	[CompilerGenerated]
	// RVA: 0x370B0A4 Offset: 0x370B0A4 VA: 0x370B0A4
	private UITable2.IUITable2Item <InitSocialInviteUITable2Template>b__75_1() { }

	[CompilerGenerated]
	// RVA: 0x370B158 Offset: 0x370B158 VA: 0x370B158
	private UITable2.IUITable2Item <InitSocialInviteUITable2Template>b__75_2() { }

	[CompilerGenerated]
	// RVA: 0x370B20C Offset: 0x370B20C VA: 0x370B20C
	private UITable2.IUITable2Item <InitSocialInviteUITable2Template>b__75_3() { }

	[CompilerGenerated]
	// RVA: 0x370B2C0 Offset: 0x370B2C0 VA: 0x370B2C0
	private int <RefreshSocialInviteList>b__91_0(UIHudMessageController.SocialInviteItemData a, UIHudMessageController.SocialInviteItemData b) { }

	// RVA: 0x370B4A0 Offset: 0x370B4A0 VA: 0x370B4A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x370B4A8 Offset: 0x370B4A8 VA: 0x370B4A8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x370B4B0 Offset: 0x370B4B0 VA: 0x370B4B0
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x370B4B8 Offset: 0x370B4B8 VA: 0x370B4B8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SocialInviteType // TypeDefIndex: 21679
{

	// Fields
	public int value__; // 0x0
	public const UIHudMessageController.SocialInviteType None = 0;
	public const UIHudMessageController.SocialInviteType MixGroup = 1;
	public const UIHudMessageController.SocialInviteType Reservation = 2;
	public const UIHudMessageController.SocialInviteType Friend = 3;
	public const UIHudMessageController.SocialInviteType Team = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SocialInviteItemData // TypeDefIndex: 21680
{

	// Fields
	public UIHudMessageController.SocialInviteType type; // 0x10
	public object data; // 0x18
	public float sortTime; // 0x20
	public ulong reservationId; // 0x28

	// Methods

	// RVA: 0x370A6B0 Offset: 0x370A6B0 VA: 0x370A6B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HistoryMessageItemList : IEasyList // TypeDefIndex: 21681
{

	// Fields
	private UIHudMessageController m_Owner; // 0x10

	// Methods

	// RVA: 0x3701D2C Offset: 0x3701D2C VA: 0x3701D2C
	public void .ctor(UIHudMessageController owner) { }

	// RVA: 0x370B4C0 Offset: 0x370B4C0 VA: 0x370B4C0 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x370B628 Offset: 0x370B628 VA: 0x370B628 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EKeyboardSource // TypeDefIndex: 21682
{

	// Fields
	public int value__; // 0x0
	public const UIHudMessageController.EKeyboardSource None = 0;
	public const UIHudMessageController.EKeyboardSource TrainingModeSend = 1;
	public const UIHudMessageController.EKeyboardSource TextChat = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21683
{

	// Fields
	public static readonly UIHudMessageController.<>c <>9; // 0x0
	public static Action <>9__47_0; // 0x8
	public static Action <>9__47_1; // 0x10

	// Methods

	// RVA: 0x370B698 Offset: 0x370B698 VA: 0x370B698
	private static void .cctor() { }

	// RVA: 0x370B6FC Offset: 0x370B6FC VA: 0x370B6FC
	public void .ctor() { }

	// RVA: 0x370B704 Offset: 0x370B704 VA: 0x370B704
	internal void <SetControllerCursorEvent>b__47_0() { }

	// RVA: 0x370B75C Offset: 0x370B75C VA: 0x370B75C
	internal void <SetControllerCursorEvent>b__47_1() { }
}
