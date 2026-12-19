// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAdminAbuseChatController : UIBaseController, IAdminAbuseHistoryItemOwner, IUIModelDataChangeObserver // TypeDefIndex: 15684
{

	// Fields
	private const float HistoryItemSpacing = 3;
	private const float CompactItemSpacing = 1;
	private const float CompactWindowWidth = 240;
	private static readonly Vector3 CompactHudOffset; // 0x0
	private const float HistoryItemMinHeight = 44;
	private const float CompactItemMinHeight = 20;
	private const int ExpandedFixedWidth = 476;
	private const float ExpandedSafeMargin = 12;
	private const int ExpandedRootPanelDepth = 4;
	private const int CompactRootPanelDepth = -3;
	private const int CompactHistoryPanelDepth = -2;
	private const int CompactButtonPanelDepth = -1;
	private const int DefaultExpandedContentDepth = 8;
	private const int GamePlayExpandedContentDepth = 195;
	private const float CompactQuickChatSpacing = 8;
	private const float QuickChatReservedHeight = 44;
	private const int ExpandedHistoryItemDepth = 10;
	private const string LocCompactPlaceholder = "T_56_D_ADMINABUSE_TIP6";
	private const string LocSendButton = "T_44_XH_ACCOUNT_VERIFICATION_SEND";
	private const float StickerBgWidth = 684;
	private const float StickerBgHeight = 200;
	private const float StickerBgLocalOffsetX = -8;
	private const float StickerBgHalfWidth = 342;
	private const float StickerBgHalfHeight = 100;
	private UIAdminAbuseChatView m_View; // 0xB0
	private Transform m_CompactRoot; // 0xB8
	private UIButton m_CompactButton; // 0xC0
	private UISprite m_CompactBackground; // 0xC8
	private UILabel m_CompactPlaceholder; // 0xD0
	private Transform m_ExpandedRoot; // 0xD8
	private UIPanel m_ExpandedPanel; // 0xE0
	private UIButton m_CloseMask; // 0xE8
	private Transform m_ComposerRoot; // 0xF0
	private UIAdminAbuseStickerController m_StickerController; // 0xF8
	private UIAdminAbuseQuickMessagePanelController m_QuickMessagePanelCtrl; // 0x100
	private UIBaseScene.AsyncUICreationRequest m_StickerCreation; // 0x108
	private UIPanel m_RootPanel; // 0x110
	private int m_CollapsedPanelDepth; // 0x118
	private bool m_HasCollapsedPanelDepth; // 0x11C
	private UIWidget m_HistoryInteraction; // 0x120
	private AdminAbuseChatHistoryFeed m_HistoryFeed; // 0x128
	private AdminAbuseChatHistoryFeed m_CompactFeed; // 0x130
	private readonly List<UIModelAdminAbuse.DisplayEntry> m_CompactEntries; // 0x138
	private bool m_HistoryTableRuntimeErrorLogged; // 0x140
	private bool m_Dirty; // 0x141
	private bool m_ChatStateDirty; // 0x142
	private bool m_HistoryDirty; // 0x143
	private bool m_CompactDirty; // 0x144
	private bool m_QuickMessageDirty; // 0x145
	private bool m_QuickMessageLayoutPending; // 0x146
	private bool m_IsExpanded; // 0x147
	private bool m_ReplayLockApplied; // 0x148
	private int m_ExpandedContentDepth; // 0x14C
	private bool m_CompactSuppressedByExternalPanel; // 0x150
	private bool m_ForceScrollBottom; // 0x151
	private float m_NextCompactExpireTime; // 0x154
	private float m_NextHistoryExpireTime; // 0x158
	private int m_UnreadCount; // 0x15C
	private ulong m_WaitingClientMessageID; // 0x160
	private string m_WaitingDraft; // 0x168
	private bool m_IsTruncatingInput; // 0x170
	private string m_CachedSendButtonText; // 0x178
	private LocLang m_CachedSendButtonLanguage; // 0x180
	private int m_LastSendButtonRemainingSeconds; // 0x184
	private bool m_HasCachedSendButtonText; // 0x188
	private bool m_HasSendButtonRemainingSeconds; // 0x189
	private Vector3 m_SendButtonBasePosition; // 0x18C
	private bool m_HasLayoutBase; // 0x198
	private Transform m_QuickChatHudTransform; // 0x1A0
	private Vector3 m_QuickChatHudBasePosition; // 0x1A8
	private Vector3 m_QuickChatHudAppliedPosition; // 0x1B4
	private bool m_QuickChatHudOffsetApplied; // 0x1C0
	private float m_LastAppliedCompactHeightForHudOffset; // 0x1C4
	private Vector3 m_LastAppliedBasePositionForHudOffset; // 0x1C8
	private float m_LastCompactHeight; // 0x1D4
	private bool m_HasCompactHudLayout; // 0x1D8
	private Vector3 m_CompactHudAnchorWorldPos; // 0x1DC
	private float m_CompactHudScale; // 0x1E8
	private float m_CompactHudAlpha; // 0x1EC
	private UIPanel m_CompactPanel; // 0x1F0
	private UIModelAdminAbuse m_Model; // 0x1F8

	// Methods

	// RVA: 0x1A4A9D0 Offset: 0x1A4A9D0 VA: 0x1A4A9D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A4AA7C Offset: 0x1A4AA7C VA: 0x1A4AA7C
	private void Log(string message, bool warning = false) { }

	// RVA: 0x1A4AB08 Offset: 0x1A4AB08 VA: 0x1A4AB08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A4B9A4 Offset: 0x1A4B9A4 VA: 0x1A4B9A4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1A4AD00 Offset: 0x1A4AD00 VA: 0x1A4AD00
	private void SetupView() { }

	// RVA: 0x1A4C088 Offset: 0x1A4C088 VA: 0x1A4C088
	private void SetupHistoryTable() { }

	// RVA: 0x1A4C6A4 Offset: 0x1A4C6A4 VA: 0x1A4C6A4
	private UIBaseScene.AsyncUICreationRequest CreateHistoryItem(Transform parent, Func<bool> valid, Action<UIAdminAbuseChatHistoryItemController> completed) { }

	// RVA: 0x1A4C87C Offset: 0x1A4C87C VA: 0x1A4C87C
	private bool TryPrepareHistoryTableRuntime() { }

	// RVA: 0x1A4C3CC Offset: 0x1A4C3CC VA: 0x1A4C3CC
	private void LogHistoryTableRuntimeError() { }

	// RVA: 0x1A4C4AC Offset: 0x1A4C4AC VA: 0x1A4C4AC
	private void RefreshHistoryInteractionBounds() { }

	// RVA: 0x1A4BE50 Offset: 0x1A4BE50 VA: 0x1A4BE50
	private void BindExtendedView() { }

	// RVA: 0x1A4CA80 Offset: 0x1A4CA80 VA: 0x1A4CA80
	private void SetupCompactFeed() { }

	// RVA: 0x1A4CD64 Offset: 0x1A4CD64 VA: 0x1A4CD64
	private void ApplyCompactPanelDepth() { }

	// RVA: 0x1A4BA10 Offset: 0x1A4BA10 VA: 0x1A4BA10
	private void ApplySafeAreaLayout() { }

	// RVA: 0x1A4D3E8 Offset: 0x1A4D3E8 VA: 0x1A4D3E8
	public void ApplyCompactHudLayout(Vector3 anchorWorldPos, float scale, float alpha) { }

	// RVA: 0x1A4CFF4 Offset: 0x1A4CFF4 VA: 0x1A4CFF4
	private void ApplyCompactLayout() { }

	// RVA: 0x1A4D244 Offset: 0x1A4D244 VA: 0x1A4D244
	private void RefreshExpandedInputBlocker() { }

	// RVA: 0x1A4AED8 Offset: 0x1A4AED8 VA: 0x1A4AED8
	private void BindEvents() { }

	// RVA: 0x1A4B6EC Offset: 0x1A4B6EC VA: 0x1A4B6EC
	protected void Refresh() { }

	// RVA: 0x1A4EC8C Offset: 0x1A4EC8C VA: 0x1A4EC8C
	private static bool IsReplayLocked() { }

	// RVA: 0x1A4D538 Offset: 0x1A4D538 VA: 0x1A4D538
	private void ApplyReplayLock() { }

	// RVA: 0x1A4ECD0 Offset: 0x1A4ECD0 VA: 0x1A4ECD0
	private static void SetColliderEnabled(Component target, bool enabled) { }

	// RVA: 0x1A4DA70 Offset: 0x1A4DA70 VA: 0x1A4DA70
	private bool CanShowAdminAbuseChat() { }

	// RVA: 0x1A4EE2C Offset: 0x1A4EE2C VA: 0x1A4EE2C
	private bool ShouldShowPlayerChatSwitchButtons() { }

	// RVA: 0x1A4DE04 Offset: 0x1A4DE04 VA: 0x1A4DE04
	private void RefreshChatState() { }

	// RVA: 0x1A4EEFC Offset: 0x1A4EEFC VA: 0x1A4EEFC
	private void RefreshPlayerChatSwitchButtons() { }

	// RVA: 0x1A4B31C Offset: 0x1A4B31C VA: 0x1A4B31C
	private void SetExpanded(bool expanded) { }

	// RVA: 0x1A4F310 Offset: 0x1A4F310 VA: 0x1A4F310
	public void OpenExpanded() { }

	// RVA: 0x1A4F408 Offset: 0x1A4F408 VA: 0x1A4F408
	public void OpenExpandedFromGamePlay() { }

	// RVA: 0x1A4F0D0 Offset: 0x1A4F0D0 VA: 0x1A4F0D0
	private void ApplyExpandedContentDepth() { }

	// RVA: 0x1A4F500 Offset: 0x1A4F500 VA: 0x1A4F500
	public void SetCompactSuppressed(bool suppressed) { }

	// RVA: 0x1A4F578 Offset: 0x1A4F578 VA: 0x1A4F578
	private void CloseExpanded() { }

	// RVA: 0x1A4DB50 Offset: 0x1A4DB50 VA: 0x1A4DB50
	private void CloseNestedPanels() { }

	// RVA: 0x1A4F5D4 Offset: 0x1A4F5D4 VA: 0x1A4F5D4
	private void OnSendClick() { }

	// RVA: 0x1A4FAB0 Offset: 0x1A4FAB0 VA: 0x1A4FAB0
	private void OnEmojiClick() { }

	// RVA: 0x1A4FF00 Offset: 0x1A4FF00 VA: 0x1A4FF00
	private void PositionStickerPanel() { }

	// RVA: 0x1A50268 Offset: 0x1A50268 VA: 0x1A50268
	private bool OnStickerSelected(ChatStickerData stickerData) { }

	// RVA: 0x1A504D4 Offset: 0x1A504D4 VA: 0x1A504D4
	private void OnQuickMessageClick() { }

	// RVA: 0x1A506F4 Offset: 0x1A506F4 VA: 0x1A506F4
	private void OpenQuickMessagePanel() { }

	// RVA: 0x1A50900 Offset: 0x1A50900 VA: 0x1A50900
	private void PositionQuickMessagePanel() { }

	// RVA: 0x1A4F944 Offset: 0x1A4F944 VA: 0x1A4F944
	public bool SendText(string text) { }

	// RVA: 0x1A50C1C Offset: 0x1A50C1C VA: 0x1A50C1C
	public bool SendPreset(uint presetID) { }

	// RVA: 0x1A50350 Offset: 0x1A50350 VA: 0x1A50350
	public bool SendSticker(ChatStickerData stickerData) { }

	// RVA: 0x1A4E12C Offset: 0x1A4E12C VA: 0x1A4E12C
	private void RefreshCompactItems() { }

	// RVA: 0x1A50D10 Offset: 0x1A50D10 VA: 0x1A50D10
	private void RefreshCompactHints(bool hasLiveContent) { }

	// RVA: 0x1A50DD8 Offset: 0x1A50DD8 VA: 0x1A50DD8
	private void ResetCompactScrollBaseline(float targetHeight) { }

	// RVA: 0x1A4E864 Offset: 0x1A4E864 VA: 0x1A4E864
	private void RefreshQuickChatHudOffset() { }

	// RVA: 0x1A510DC Offset: 0x1A510DC VA: 0x1A510DC
	private bool CanPlaceQuickChatBelow(float baseY, float offset) { }

	// RVA: 0x1A4DCBC Offset: 0x1A4DCBC VA: 0x1A4DCBC
	private void RestoreQuickChatHudOffset() { }

	// RVA: 0x1A4E6DC Offset: 0x1A4E6DC VA: 0x1A4E6DC
	private void RefreshHistoryItems() { }

	// RVA: 0x1A512C8 Offset: 0x1A512C8 VA: 0x1A512C8 Slot: 56
	public float GetHistoryItemWidth() { }

	// RVA: 0x1A51448 Offset: 0x1A51448 VA: 0x1A51448
	private void OnHistoryItemClick(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A52078 Offset: 0x1A52078 VA: 0x1A52078
	public void ReportChatEntry(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A51A48 Offset: 0x1A51A48 VA: 0x1A51A48
	private string BuildCopyText(string text) { }

	// RVA: 0x1A520DC Offset: 0x1A520DC VA: 0x1A520DC
	private void CopyAdminAbuseText(object content) { }

	// RVA: 0x1A522B0 Offset: 0x1A522B0 VA: 0x1A522B0
	private void QuickReportAdminAbuseChat(object content) { }

	// RVA: 0x1A51B00 Offset: 0x1A51B00 VA: 0x1A51B00
	private MessageInfo GetOrCreateReportMessageInfo(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A52850 Offset: 0x1A52850 VA: 0x1A52850
	private BaseProfileInfo ResolveReportSenderInfo(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A51C68 Offset: 0x1A51C68 VA: 0x1A51C68
	private List<MessageInfo> BuildReportContext(UIModelAdminAbuse.DisplayEntry target, MessageInfo targetMessage) { }

	// RVA: 0x1A52B40 Offset: 0x1A52B40 VA: 0x1A52B40
	public void BlockChatEntry(UIModelAdminAbuse.DisplayEntry entry) { }

	// RVA: 0x1A52C38 Offset: 0x1A52C38 VA: 0x1A52C38
	private void OnUnreadClick() { }

	// RVA: 0x1A4F2BC Offset: 0x1A4F2BC VA: 0x1A4F2BC
	private void RefreshUnread() { }

	// RVA: 0x1A52C8C Offset: 0x1A52C8C VA: 0x1A52C8C
	private void OnPlayerChatEnableClick() { }

	// RVA: 0x1A52E50 Offset: 0x1A52E50 VA: 0x1A52E50
	private void OnPlayerChatDisableClick() { }

	// RVA: 0x1A52CE8 Offset: 0x1A52CE8 VA: 0x1A52CE8
	private void RequestPlayerChatSwitch(bool enabled) { }

	// RVA: 0x1A4F7C0 Offset: 0x1A4F7C0 VA: 0x1A4F7C0
	private int CountTextElements(string text) { }

	// RVA: 0x1A4F890 Offset: 0x1A4F890 VA: 0x1A4F890
	private int GetChatMaxTextLength() { }

	// RVA: 0x1A52EAC Offset: 0x1A52EAC VA: 0x1A52EAC
	private char OnInputValidate(string text, int charIndex, char addedChar) { }

	// RVA: 0x1A53048 Offset: 0x1A53048 VA: 0x1A53048
	private void OnInputChanged() { }

	// RVA: 0x1A4D7EC Offset: 0x1A4D7EC VA: 0x1A4D7EC
	private void RefreshSendButtonLabel() { }

	// RVA: 0x1A53234 Offset: 0x1A53234 VA: 0x1A53234
	private void LateUpdate() { }

	// RVA: 0x1A53358 Offset: 0x1A53358 VA: 0x1A53358
	private void Update() { }

	// RVA: 0x1A53688 Offset: 0x1A53688 VA: 0x1A53688 Slot: 57
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1A538FC Offset: 0x1A538FC VA: 0x1A538FC Slot: 58
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1A5395C Offset: 0x1A5395C VA: 0x1A5395C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1A53B70 Offset: 0x1A53B70 VA: 0x1A53B70 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1A53EC4 Offset: 0x1A53EC4 VA: 0x1A53EC4 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1A53C68 Offset: 0x1A53C68 VA: 0x1A53C68
	private void HideChatVisuals() { }

	// RVA: 0x1A54160 Offset: 0x1A54160 VA: 0x1A54160
	public void .ctor() { }

	// RVA: 0x1A5428C Offset: 0x1A5428C VA: 0x1A5428C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x1A542E4 Offset: 0x1A542E4 VA: 0x1A542E4
	private bool <OnEmojiClick>b__115_0() { }

	[CompilerGenerated]
	// RVA: 0x1A54318 Offset: 0x1A54318 VA: 0x1A54318
	private void <OnEmojiClick>b__115_1(UIBaseController controller) { }

	// RVA: 0x1A544A0 Offset: 0x1A544A0 VA: 0x1A544A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A544A8 Offset: 0x1A544A8 VA: 0x1A544A8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1A544B0 Offset: 0x1A544B0 VA: 0x1A544B0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1A544B8 Offset: 0x1A544B8 VA: 0x1A544B8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1A544C0 Offset: 0x1A544C0 VA: 0x1A544C0
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class AdminAbuseReportCallbackData // TypeDefIndex: 15682
{

	// Fields
	public readonly MessageInfo ReportMessage; // 0x10
	public readonly List<MessageInfo> Context; // 0x18
	public readonly uint ReporteePlayerID; // 0x20

	// Methods

	// RVA: 0x1A544C8 Offset: 0x1A544C8 VA: 0x1A544C8
	public void .ctor(MessageInfo reportMessage, List<MessageInfo> context, uint reporteePlayerID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 15683
{

	// Fields
	public Action<UIAdminAbuseChatHistoryItemController> completed; // 0x10

	// Methods

	// RVA: 0x1A54524 Offset: 0x1A54524 VA: 0x1A54524
	public void .ctor() { }

	// RVA: 0x1A5452C Offset: 0x1A5452C VA: 0x1A5452C
	internal void <CreateHistoryItem>b__0(UIBaseController controller) { }
}
