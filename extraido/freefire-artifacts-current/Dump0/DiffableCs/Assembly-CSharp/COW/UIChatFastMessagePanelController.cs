// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIChatFastMessagePanelController : UIBaseController, IEasyList // TypeDefIndex: 16208
{

	// Fields
	protected UIChatFastMessagePanelView m_View; // 0xB0
	private List<AroundGameQuickChatData> m_CurrentDataList; // 0xB8
	private ChatChannelInfo m_Data; // 0xC0

	// Properties
	public ChatChannelInfo ChatChannelInfo { get; }

	// Methods

	// RVA: 0x1C87E74 Offset: 0x1C87E74 VA: 0x1C87E74
	public ChatChannelInfo get_ChatChannelInfo() { }

	// RVA: 0x1C88070 Offset: 0x1C88070 VA: 0x1C88070
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C88114 Offset: 0x1C88114 VA: 0x1C88114 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C884E0 Offset: 0x1C884E0 VA: 0x1C884E0
	private void OnMaskButtonClick() { }

	// RVA: 0x1C8853C Offset: 0x1C8853C VA: 0x1C8853C
	private void RefreshViewData() { }

	// RVA: 0x1C88664 Offset: 0x1C88664 VA: 0x1C88664 Slot: 58
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1C8873C Offset: 0x1C8873C VA: 0x1C8873C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C88820 Offset: 0x1C88820 VA: 0x1C88820
	public void SetData(ChatChannelInfo info) { }

	// RVA: 0x1C88890 Offset: 0x1C88890 VA: 0x1C88890
	public void UpdatePanelDepth(int depth) { }

	// RVA: 0x1C88404 Offset: 0x1C88404 VA: 0x1C88404
	public void SetSplitMaskEnabled(bool enabled) { }

	// RVA: 0x1C88920 Offset: 0x1C88920 VA: 0x1C88920
	public void .ctor() { }

	// RVA: 0x1C889D8 Offset: 0x1C889D8 VA: 0x1C889D8
	public void <>iFixBaseProxy_OnUIInit() { }
}
