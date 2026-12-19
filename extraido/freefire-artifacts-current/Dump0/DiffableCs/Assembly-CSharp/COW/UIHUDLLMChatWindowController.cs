// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDLLMChatWindowController : UIBaseController, IAIChatDraggableItem // TypeDefIndex: 17379
{

	// Fields
	private UIHUDLLMChatWindowView m_View; // 0xB0
	private UIModelAIChat m_ModelAIChat; // 0xB8
	private UIHUDLLMChatContainerController m_ContainerCtrl; // 0xC0
	private List<LLMMessageInfo> m_MessageList; // 0xC8
	private bool m_RebuildMessageListTable2; // 0xD0
	private UIHudUGC_LLMChatController parentCtrl; // 0xD8
	private UnityHttpRequest request; // 0xE0
	private GameObject ContentNode; // 0xE8
	private UIScrollView MessageList; // 0xF0
	private GameObject EmptyNode; // 0xF8
	private UITable2 MessageListTable2; // 0x100
	protected int lastItemIndex; // 0x108
	protected int firstItemIndex; // 0x10C
	protected const int ITEM_COUNT_PERPAGE = 10;
	protected UIHUDLLMChatMessageItemController m_TempMessageItem; // 0x110
	protected int ScrollViewWidth; // 0x118
	protected UITable2.Margin MessageMargin; // 0x120
	private int BannerOffset; // 0x128
	private bool m_IsGenerating; // 0x12C
	public UIAtlas PersonaAtlas; // 0x130
	public string PersonaSpriteName; // 0x138
	public UIAtlas UserAtlas; // 0x140
	public string UserSpriteName; // 0x148
	private double LastSearchTime; // 0x150

	// Methods

	// RVA: 0x2226930 Offset: 0x2226930 VA: 0x2226930
	public static ResourceID GetResourceID() { }

	// RVA: 0x22269DC Offset: 0x22269DC VA: 0x22269DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2226D1C Offset: 0x2226D1C VA: 0x2226D1C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2227064 Offset: 0x2227064 VA: 0x2227064 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x22270C8 Offset: 0x22270C8 VA: 0x22270C8 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x22272F0 Offset: 0x22272F0 VA: 0x22272F0
	public void UpdateMessageList(bool rebuild) { }

	// RVA: 0x2227508 Offset: 0x2227508 VA: 0x2227508 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2227790 Offset: 0x2227790 VA: 0x2227790 Slot: 56
	public void SetContainerWidgetPosition(Vector3 location) { }

	// RVA: 0x2227848 Offset: 0x2227848 VA: 0x2227848 Slot: 57
	public Vector2 GetContainerWidgetSize() { }

	// RVA: 0x22278CC Offset: 0x22278CC VA: 0x22278CC Slot: 58
	public Transform GetContainerWidgetTransform() { }

	// RVA: 0x222793C Offset: 0x222793C VA: 0x222793C Slot: 59
	public bool IsDragging() { }

	// RVA: 0x222725C Offset: 0x222725C VA: 0x222725C Slot: 60
	public Vector2 GetBound() { }

	// RVA: 0x2226E20 Offset: 0x2226E20 VA: 0x2226E20
	public void RefreshContentNode() { }

	// RVA: 0x2227370 Offset: 0x2227370 VA: 0x2227370
	public void RefreshContentNodeBaseView() { }

	// RVA: 0x222761C Offset: 0x222761C VA: 0x222761C
	public void RefreshLastMessage() { }

	// RVA: 0x2226FB4 Offset: 0x2226FB4 VA: 0x2226FB4
	public void RebuildMessageList() { }

	// RVA: 0x222742C Offset: 0x222742C VA: 0x222742C
	public void UpdateNewMessageList() { }

	// RVA: 0x222830C Offset: 0x222830C VA: 0x222830C
	protected void RebuildMessageListTable2(int fromIndex, int toIndex, bool isRebuild) { }

	// RVA: 0x2228B04 Offset: 0x2228B04 VA: 0x2228B04
	public UIWidget GetMaskWidget() { }

	// RVA: 0x22279D8 Offset: 0x22279D8 VA: 0x22279D8
	private UIChatBaseContainerController GetOrCreateContainerCtrl() { }

	// RVA: 0x2227C48 Offset: 0x2227C48 VA: 0x2227C48
	private void InitChatTemplate() { }

	// RVA: 0x2227D80 Offset: 0x2227D80 VA: 0x2227D80
	private void RefreshChatBottomLeft() { }

	// RVA: 0x2228C70 Offset: 0x2228C70 VA: 0x2228C70 Slot: 61
	public virtual void GetMessageList() { }

	// RVA: 0x2227DE0 Offset: 0x2227DE0 VA: 0x2227DE0
	private void RefreshDefaultContent() { }

	// RVA: 0x2227F60 Offset: 0x2227F60 VA: 0x2227F60
	private Vector2 GetItemSize(LLMMessageInfo info) { }

	// RVA: 0x2228160 Offset: 0x2228160 VA: 0x2228160
	private void ScrollToBottom() { }

	// RVA: 0x2228D58 Offset: 0x2228D58 VA: 0x2228D58
	private void OnStopMoving() { }

	// RVA: 0x2228E28 Offset: 0x2228E28 VA: 0x2228E28
	private bool IsAtTop() { }

	// RVA: 0x2228A04 Offset: 0x2228A04 VA: 0x2228A04
	public bool IsAtBottom() { }

	// RVA: 0x2226DC4 Offset: 0x2226DC4 VA: 0x2226DC4
	private void ResetDefaultInputValue() { }

	// RVA: 0x2228F28 Offset: 0x2228F28 VA: 0x2228F28
	public bool CheckSearchDuringCD() { }

	// RVA: 0x2229034 Offset: 0x2229034 VA: 0x2229034
	private void OnEnterBtnClick() { }

	// RVA: 0x22295F4 Offset: 0x22295F4 VA: 0x22295F4
	private void OnCloseBtnClick() { }

	// RVA: 0x22296CC Offset: 0x22296CC VA: 0x22296CC
	private void OnInputContainerChange() { }

	// RVA: 0x2228B6C Offset: 0x2228B6C VA: 0x2228B6C
	private void RefreshSendDisableMask() { }

	// RVA: 0x222972C Offset: 0x222972C VA: 0x222972C
	private void AfterSendSuccess() { }

	// RVA: 0x2229520 Offset: 0x2229520 VA: 0x2229520
	public void AddLoadingMessageToList(bool isSelf) { }

	// RVA: 0x22294AC Offset: 0x22294AC VA: 0x22294AC
	private void AddSendingMessageToList(string content) { }

	// RVA: 0x22297B0 Offset: 0x22297B0 VA: 0x22297B0
	private void AddMessageToList(string content, bool isSelf, bool isLoading) { }

	// RVA: 0x2229BE0 Offset: 0x2229BE0 VA: 0x2229BE0
	public void ChangePersonaNickName(string name) { }

	// RVA: 0x2229D34 Offset: 0x2229D34 VA: 0x2229D34
	public void ChangePersonaHeadIcon(string spriteID) { }

	// RVA: 0x2229EB4 Offset: 0x2229EB4 VA: 0x2229EB4
	public void ChangeUserHeadIcon(string spriteID) { }

	// RVA: 0x2229DB0 Offset: 0x2229DB0 VA: 0x2229DB0
	public void ChangePersonaSprite(string spriteID) { }

	// RVA: 0x2229F30 Offset: 0x2229F30 VA: 0x2229F30
	public void ChangeUserSprite(string spriteID) { }

	// RVA: 0x222A034 Offset: 0x222A034 VA: 0x222A034
	public void ChangeOffset(Vector2 offset) { }

	// RVA: 0x222A0C4 Offset: 0x222A0C4 VA: 0x222A0C4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x222A1BC Offset: 0x222A1BC VA: 0x222A1BC
	private UITable2.IUITable2Item <InitChatTemplate>b__43_0() { }

	[CompilerGenerated]
	// RVA: 0x222A268 Offset: 0x222A268 VA: 0x222A268
	private void <ChangePersonaSprite>b__66_0(UIAtlas atlas, string spriteName) { }

	[CompilerGenerated]
	// RVA: 0x222A358 Offset: 0x222A358 VA: 0x222A358
	private void <ChangeUserSprite>b__67_0(UIAtlas atlas, string spriteName) { }

	// RVA: 0x222A448 Offset: 0x222A448 VA: 0x222A448
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x222A450 Offset: 0x222A450 VA: 0x222A450
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x222A458 Offset: 0x222A458 VA: 0x222A458
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x222A460 Offset: 0x222A460 VA: 0x222A460
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x222A468 Offset: 0x222A468 VA: 0x222A468
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
