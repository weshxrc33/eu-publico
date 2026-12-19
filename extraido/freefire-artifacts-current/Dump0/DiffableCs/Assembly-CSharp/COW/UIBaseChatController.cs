// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBaseChatController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19829
{

	// Fields
	[CompilerGenerated]
	private ChatChannelInfo <curShowChannel>k__BackingField; // 0xB0
	protected UIModelChat m_Model; // 0xB8
	protected List<MessageInfo> m_MessageList; // 0xC0
	protected int lastItemIndex; // 0xC8
	protected int firstItemIndex; // 0xCC
	protected const int ITEM_COUNT_PERPAGE = 10;
	protected EChatInterfaceType m_InterfaceType; // 0xD0
	protected GameObject ContentNode; // 0xD8
	protected UIScrollView MessageList; // 0xE0
	protected GameObject EmptyNode; // 0xE8
	protected UIChatBottomLeftController m_ChatBottomLeftController; // 0xF0
	protected Transform BottomLeftTrans; // 0xF8
	protected UITable2 MessageListTable2; // 0x100
	protected UIBaseChatItemController m_ChatMessageItemController; // 0x108
	protected int ScrollViewWidth; // 0x110
	protected UITable2.Margin MessageMargin; // 0x118
	private uint m_DelayCallBuildMessageList; // 0x120
	private HashSet<ulong> m_UGCMapExposureLogSet; // 0x128
	private bool m_RebuildMessageListTable2; // 0x130

	// Properties
	public ChatChannelInfo curShowChannel { get; set; }
	public EChatInterfaceType InterfaceType { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2D8526C Offset: 0x2D8526C VA: 0x2D8526C
	public ChatChannelInfo get_curShowChannel() { }

	[CompilerGenerated]
	// RVA: 0x2D85274 Offset: 0x2D85274 VA: 0x2D85274
	protected void set_curShowChannel(ChatChannelInfo value) { }

	// RVA: 0x2D8527C Offset: 0x2D8527C VA: 0x2D8527C
	public EChatInterfaceType get_InterfaceType() { }

	// RVA: 0x2D852DC Offset: 0x2D852DC VA: 0x2D852DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D853F0 Offset: 0x2D853F0 VA: 0x2D853F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2D85520 Offset: 0x2D85520 VA: 0x2D85520 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2D85684 Offset: 0x2D85684 VA: 0x2D85684 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D8576C Offset: 0x2D8576C VA: 0x2D8576C Slot: 60
	protected virtual ChatChannelInfo GetCurShowChannel() { }

	// RVA: 0x2D8588C Offset: 0x2D8588C VA: 0x2D8588C Slot: 61
	protected virtual void AfterInit() { }

	// RVA: 0x2D85A24 Offset: 0x2D85A24 VA: 0x2D85A24 Slot: 62
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D85AF8 Offset: 0x2D85AF8 VA: 0x2D85AF8 Slot: 63
	protected virtual void OnChatDataChanged(uint propID, object[] param) { }

	// RVA: 0x2D85E9C Offset: 0x2D85E9C VA: 0x2D85E9C Slot: 64
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D85F4C Offset: 0x2D85F4C VA: 0x2D85F4C Slot: 65
	protected virtual uint GetChatInterestedPropID() { }

	// RVA: 0x2D85FAC Offset: 0x2D85FAC VA: 0x2D85FAC Slot: 66
	public virtual void RefreshContentNode() { }

	// RVA: 0x2D86370 Offset: 0x2D86370 VA: 0x2D86370 Slot: 67
	public virtual void AfterSendSuccess() { }

	// RVA: 0x2D863CC Offset: 0x2D863CC VA: 0x2D863CC
	public List<MessageInfo> GetMessageInfosBeforeCertainInfo(MessageInfo info, int length) { }

	// RVA: 0x2D867E8 Offset: 0x2D867E8 VA: 0x2D867E8 Slot: 68
	protected virtual void InitView() { }

	// RVA: 0x2D855D4 Offset: 0x2D855D4 VA: 0x2D855D4
	protected void RebuildMessageList() { }

	// RVA: 0x2D85D54 Offset: 0x2D85D54 VA: 0x2D85D54
	protected void UpdateNewMessageList() { }

	// RVA: 0x2D871F0 Offset: 0x2D871F0 VA: 0x2D871F0
	protected void RefreshMessageList() { }

	// RVA: 0x2D874A0 Offset: 0x2D874A0 VA: 0x2D874A0
	protected void ShowFastMessageFistTime(bool resetFirstShow = false) { }

	// RVA: 0x2D87594 Offset: 0x2D87594 VA: 0x2D87594 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D87674 Offset: 0x2D87674 VA: 0x2D87674 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D86F44 Offset: 0x2D86F44 VA: 0x2D86F44
	public bool IsAtBottom() { }

	// RVA: 0x2D876E4 Offset: 0x2D876E4 VA: 0x2D876E4
	private bool IsAtTop() { }

	// RVA: 0x2D87044 Offset: 0x2D87044 VA: 0x2D87044
	public void ScrollToBottom() { }

	// RVA: 0x2D87878 Offset: 0x2D87878 VA: 0x2D87878 Slot: 69
	public virtual void GetMessageList() { }

	// RVA: 0x2D87AEC Offset: 0x2D87AEC VA: 0x2D87AEC
	protected void OnStopMoving() { }

	// RVA: 0x2D87BBC Offset: 0x2D87BBC VA: 0x2D87BBC
	private void SetMessageList(bool recover) { }

	// RVA: 0x2D87D14 Offset: 0x2D87D14 VA: 0x2D87D14
	protected void InitChatTemplate() { }

	// RVA: 0x2D86844 Offset: 0x2D86844 VA: 0x2D86844
	protected void RebuildMessageListTable2(int fromIndex, int toIndex, bool isRebuild) { }

	// RVA: 0x2D87E4C Offset: 0x2D87E4C VA: 0x2D87E4C
	private Vector2 GetItemSize(MessageInfo info) { }

	// RVA: 0x2D877E4 Offset: 0x2D877E4 VA: 0x2D877E4
	public void CheckUGCMapExposure() { }

	// RVA: 0x2D88080 Offset: 0x2D88080 VA: 0x2D88080
	public void CheckUGCMapExposureByIndex(int index, bool force = false) { }

	// RVA: 0x2D884C0 Offset: 0x2D884C0 VA: 0x2D884C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2D885D0 Offset: 0x2D885D0 VA: 0x2D885D0
	private void <OnUIOpen>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x2D88694 Offset: 0x2D88694 VA: 0x2D88694
	private UITable2.IUITable2Item <InitChatTemplate>b__50_0() { }

	// RVA: 0x2D88740 Offset: 0x2D88740 VA: 0x2D88740
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D88748 Offset: 0x2D88748 VA: 0x2D88748
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2D88750 Offset: 0x2D88750 VA: 0x2D88750
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2D88758 Offset: 0x2D88758 VA: 0x2D88758
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClanChatTemplate // TypeDefIndex: 19828
{

	// Fields
	public int value__; // 0x0
	public const UIBaseChatController.ClanChatTemplate NormalChat = 0;
}
