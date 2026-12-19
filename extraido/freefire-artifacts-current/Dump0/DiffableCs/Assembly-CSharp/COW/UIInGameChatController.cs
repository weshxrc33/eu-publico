// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInGameChatController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19529
{

	// Fields
	private UIInGameChatView m_View; // 0xB0
	protected UIModelInGameChat m_Model; // 0xB8
	private UIInGameChatContainerController m_ContainerCtrl; // 0xC0
	private List<ClientInGameChatMessage> m_MessageList; // 0xC8
	private bool m_RebuildMessageListTable2; // 0xD0
	private GameObject ContentNode; // 0xD8
	private UIScrollView MessageList; // 0xE0
	private GameObject EmptyNode; // 0xE8
	private UITable2 MessageListTable2; // 0xF0
	protected int ScrollViewWidth; // 0xF8
	protected int lastItemIndex; // 0xFC
	protected int firstItemIndex; // 0x100
	protected const int ITEM_COUNT_PERPAGE = 10;
	protected UIInGameChatMessageItemController m_ChatMessageItemController; // 0x108
	protected UITable2.Margin MessageMargin; // 0x110
	private uint m_DelayCallBuildMessageList; // 0x118
	private uint m_DelayCallCheckMicrophoneValid; // 0x11C
	private UIInGameChatVoiceToTextController m_VoiceToTextController; // 0x120
	private UIHUDUGCChatStickerController m_StickerController; // 0x128
	private UIHUDUGCChatFastMessagePanelController m_FastMessageController; // 0x130
	private UIModelAntiAddiction m_ModelAntiAddiction; // 0x138
	private uint m_SendMessageCDCallID; // 0x140
	private StringBuilder m_SendMessageCDText; // 0x148
	private const int INPUT_WIDTH_PER_HIDDEN_RIGHT_BUTTON = 54;
	private const int INPUT_WIDTH_WITHOUT_VOICE_BUTTON = 60;
	private const int PIN_CONTAINER_BOTTOM_GAP = 8;
	private int m_DefaultInputWidgetWidth; // 0x150
	private int m_DefaultInputBgWidth; // 0x154
	private int m_DefaultInputDefaultLabelWidth; // 0x158
	private Vector3 m_DefaultInputWidgetPosition; // 0x15C
	private Vector3 m_DefaultOpenStickerBtnPosition; // 0x168
	private Vector3 m_DefaultFastMessageBtnPosition; // 0x174
	private MBMGNEHNEAG m_CurMsgType; // 0x180
	private uint m_DelayCallAutoDismissPin; // 0x184
	private int m_DefaultMessageContainerTopAnchor; // 0x188
	private bool m_IsPinMessageVisible; // 0x18C
	private bool m_IsChatContentReady; // 0x18D
	private ClientInGameSystemPinMessage m_CurrentPinMessage; // 0x190
	private float m_PinMessageStartTime; // 0x198
	private int m_DefaultSMPBgHeight; // 0x19C
	private int m_DefaultSMPTextHeight; // 0x1A0
	private static readonly int[] m_MicPermissions; // 0x0

	// Methods

	// RVA: 0x2C14C90 Offset: 0x2C14C90 VA: 0x2C14C90
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C14D44 Offset: 0x2C14D44 VA: 0x2C14D44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C157C8 Offset: 0x2C157C8 VA: 0x2C157C8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2C15A94 Offset: 0x2C15A94 VA: 0x2C15A94 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C15D3C Offset: 0x2C15D3C VA: 0x2C15D3C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2C15FA4 Offset: 0x2C15FA4 VA: 0x2C15FA4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2C16014 Offset: 0x2C16014 VA: 0x2C16014
	private void OnSocialSettingsChanged() { }

	// RVA: 0x2C15554 Offset: 0x2C15554 VA: 0x2C15554
	private void RefreshSocialFeatureState() { }

	// RVA: 0x2C161B8 Offset: 0x2C161B8 VA: 0x2C161B8
	private void RefreshInputLayout(bool stickerEnabled, bool fastMessageEnabled, bool voiceEnabled) { }

	// RVA: 0x2C16398 Offset: 0x2C16398 VA: 0x2C16398 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] objs) { }

	// RVA: 0x2C16824 Offset: 0x2C16824 VA: 0x2C16824 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C168E0 Offset: 0x2C168E0 VA: 0x2C168E0
	public void ShowSystemPinMessage(string title, uint timestamp, string content, float displayDuration = 5) { }

	// RVA: 0x2C16EA4 Offset: 0x2C16EA4 VA: 0x2C16EA4
	public void HideSystemPinMessage() { }

	// RVA: 0x2C16F24 Offset: 0x2C16F24 VA: 0x2C16F24
	private void ClearSystemPinMessageView() { }

	// RVA: 0x2C15C28 Offset: 0x2C15C28 VA: 0x2C15C28
	private void PauseSystemPinMessage() { }

	// RVA: 0x2C15DD8 Offset: 0x2C15DD8 VA: 0x2C15DD8
	private void TryShowNextSystemPinMessage() { }

	// RVA: 0x2C16590 Offset: 0x2C16590 VA: 0x2C16590
	public void UpdateMessageList(bool rebuild) { }

	// RVA: 0x2C1737C Offset: 0x2C1737C VA: 0x2C1737C
	private void RefreshAntiAddictionBRView() { }

	// RVA: 0x2C16678 Offset: 0x2C16678 VA: 0x2C16678
	public void RefreshContentNode() { }

	// RVA: 0x2C171DC Offset: 0x2C171DC VA: 0x2C171DC
	public void RebuildMessageList() { }

	// RVA: 0x2C1728C Offset: 0x2C1728C VA: 0x2C1728C
	public void UpdateNewMessageList() { }

	// RVA: 0x2C179B4 Offset: 0x2C179B4 VA: 0x2C179B4
	protected void RebuildMessageListTable2(int fromIndex, int toIndex, bool isRebuild) { }

	// RVA: 0x2C18850 Offset: 0x2C18850 VA: 0x2C18850
	private void OnPinMessageAutoDismiss() { }

	// RVA: 0x2C188B4 Offset: 0x2C188B4 VA: 0x2C188B4
	private void OnSMPCloseBtnClick() { }

	// RVA: 0x2C16BD4 Offset: 0x2C16BD4 VA: 0x2C16BD4
	private void AdjustPinContainerHeight() { }

	// RVA: 0x2C16D54 Offset: 0x2C16D54 VA: 0x2C16D54
	private void CompressMessageContainerHeight() { }

	// RVA: 0x2C1703C Offset: 0x2C1703C VA: 0x2C1703C
	private void RestoreMessageContainerHeight() { }

	// RVA: 0x2C18914 Offset: 0x2C18914 VA: 0x2C18914
	private void RefreshMessageContainerLayout() { }

	// RVA: 0x2C18A0C Offset: 0x2C18A0C VA: 0x2C18A0C
	private void OnEnterBtnClick() { }

	// RVA: 0x2C190E0 Offset: 0x2C190E0 VA: 0x2C190E0
	private void OnOpenStickerBtnClick() { }

	// RVA: 0x2C1948C Offset: 0x2C1948C VA: 0x2C1948C
	private void OnOpenFastMessageBtnClick() { }

	// RVA: 0x2C192EC Offset: 0x2C192EC VA: 0x2C192EC
	private int GetOverlayBasePanelDepth() { }

	// RVA: 0x2C19698 Offset: 0x2C19698 VA: 0x2C19698
	private bool IsControllerPanel(Transform panelTransform, UIBaseController controller) { }

	// RVA: 0x2C18E74 Offset: 0x2C18E74 VA: 0x2C18E74
	private void RefreshDefaultInputValue() { }

	// RVA: 0x2C15908 Offset: 0x2C15908 VA: 0x2C15908
	private void ResetDefaultInputValue() { }

	// RVA: 0x2C197F4 Offset: 0x2C197F4 VA: 0x2C197F4
	private void OnVoiceToTextBtnClick() { }

	// RVA: 0x2C19A1C Offset: 0x2C19A1C VA: 0x2C19A1C
	private void OpenVoiceToTextUI() { }

	// RVA: 0x2C15744 Offset: 0x2C15744 VA: 0x2C15744
	private void OnInputChanged() { }

	// RVA: 0x2C19DBC Offset: 0x2C19DBC VA: 0x2C19DBC
	private void OnNewMessageBtnClick() { }

	// RVA: 0x2C19E20 Offset: 0x2C19E20 VA: 0x2C19E20
	private void OnVoiceToTextPanelVisibleChange(bool isVisible) { }

	// RVA: 0x2C19F80 Offset: 0x2C19F80 VA: 0x2C19F80
	private void OnVoiceToTextRecognizedText(string text) { }

	// RVA: 0x2C1760C Offset: 0x2C1760C VA: 0x2C1760C
	private UIChatBaseContainerController GetOrCreateContainerCtrl() { }

	// RVA: 0x2C1787C Offset: 0x2C1787C VA: 0x2C1787C
	private void InitChatTemplate() { }

	// RVA: 0x2C17160 Offset: 0x2C17160 VA: 0x2C17160
	public void RefreshContentNodeBaseView() { }

	// RVA: 0x2C1A18C Offset: 0x2C1A18C VA: 0x2C1A18C Slot: 58
	public virtual void GetMessageList() { }

	// RVA: 0x2C1A00C Offset: 0x2C1A00C VA: 0x2C1A00C
	private void RefreshDefaultContent() { }

	// RVA: 0x2C18638 Offset: 0x2C18638 VA: 0x2C18638
	private Vector2 GetItemSize(ClientInGameChatMessage info) { }

	// RVA: 0x2C1820C Offset: 0x2C1820C VA: 0x2C1820C
	private void ScrollToBottom(bool force = false) { }

	// RVA: 0x2C1A8D4 Offset: 0x2C1A8D4 VA: 0x2C1A8D4
	private void OnScrollToBottomBtnClick() { }

	// RVA: 0x2C1A938 Offset: 0x2C1A938 VA: 0x2C1A938
	private void OnStopMoving() { }

	// RVA: 0x2C1810C Offset: 0x2C1810C VA: 0x2C1810C
	private bool IsAtBottom() { }

	// RVA: 0x2C1AA08 Offset: 0x2C1AA08 VA: 0x2C1AA08
	private bool IsAtTop() { }

	// RVA: 0x2C1AB08 Offset: 0x2C1AB08 VA: 0x2C1AB08
	private void LateUpdate() { }

	// RVA: 0x2C18450 Offset: 0x2C18450 VA: 0x2C18450
	private void SetNewMessageBtnVisible(bool visible) { }

	// RVA: 0x2C1ABA0 Offset: 0x2C1ABA0 VA: 0x2C1ABA0
	public void .ctor() { }

	// RVA: 0x2C1AC6C Offset: 0x2C1AC6C VA: 0x2C1AC6C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2C1ACF8 Offset: 0x2C1ACF8 VA: 0x2C1ACF8
	private void <OnUIOpen>b__44_0() { }

	[CompilerGenerated]
	// RVA: 0x2C1ADB4 Offset: 0x2C1ADB4 VA: 0x2C1ADB4
	private void <OnVoiceToTextBtnClick>b__77_0(Dictionary<int, bool> results) { }

	[CompilerGenerated]
	// RVA: 0x2C1AF9C Offset: 0x2C1AF9C VA: 0x2C1AF9C
	private void <OnVoiceToTextBtnClick>b__77_1() { }

	[CompilerGenerated]
	// RVA: 0x2C1AFDC Offset: 0x2C1AFDC VA: 0x2C1AFDC
	private void <OpenVoiceToTextUI>b__78_0() { }

	[CompilerGenerated]
	// RVA: 0x2C1B01C Offset: 0x2C1B01C VA: 0x2C1B01C
	private UITable2.IUITable2Item <InitChatTemplate>b__84_0() { }

	// RVA: 0x2C1B0C8 Offset: 0x2C1B0C8 VA: 0x2C1B0C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C1B0D0 Offset: 0x2C1B0D0 VA: 0x2C1B0D0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2C1B0D8 Offset: 0x2C1B0D8 VA: 0x2C1B0D8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C1B0E0 Offset: 0x2C1B0E0 VA: 0x2C1B0E0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2C1B0E8 Offset: 0x2C1B0E8 VA: 0x2C1B0E8
	public void <>iFixBaseProxy_OnUIClose() { }
}
