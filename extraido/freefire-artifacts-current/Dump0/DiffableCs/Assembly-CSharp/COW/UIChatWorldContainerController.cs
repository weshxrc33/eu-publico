// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatWorldContainerController : UIChatBaseContainerController, IUIModelDataChangeObserver // TypeDefIndex: 20010
{

	// Fields
	private UIChatWorldContainerView m_View; // 0xB0
	private UIModelChat m_Model; // 0xB8
	private uint m_UpdateLiftTopCallID; // 0xC0
	private uint m_HideLiftTopCallID; // 0xC4
	private Queue<MessageInfo> m_LiftTopMessageList; // 0xC8
	private int m_DefaultBottomValue; // 0xD0
	private int m_PanelIncrement; // 0xD4
	private UIChatWorldContainerLiftTopMessageController m_LeftTopMessageCtrl; // 0xD8

	// Methods

	// RVA: 0x2EB1EEC Offset: 0x2EB1EEC VA: 0x2EB1EEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EB1F98 Offset: 0x2EB1F98 VA: 0x2EB1F98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EB2294 Offset: 0x2EB2294 VA: 0x2EB2294 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2EB23A4 Offset: 0x2EB23A4 VA: 0x2EB23A4 Slot: 56
	public override GameObject GetContentNode() { }

	// RVA: 0x2EB240C Offset: 0x2EB240C VA: 0x2EB240C Slot: 57
	public override GameObject GetEmptyNode() { }

	// RVA: 0x2EB2474 Offset: 0x2EB2474 VA: 0x2EB2474 Slot: 58
	public override UIScrollView GetMessageList() { }

	// RVA: 0x2EB24DC Offset: 0x2EB24DC VA: 0x2EB24DC Slot: 59
	public override UITable2 GetMessageListTable2() { }

	// RVA: 0x2EB2544 Offset: 0x2EB2544 VA: 0x2EB2544 Slot: 60
	public override void InitWidget(Transform parent) { }

	// RVA: 0x2EB26EC Offset: 0x2EB26EC VA: 0x2EB26EC Slot: 61
	public override void RefreshContentNode() { }

	// RVA: 0x2EB2748 Offset: 0x2EB2748 VA: 0x2EB2748 Slot: 62
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EB28D0 Offset: 0x2EB28D0 VA: 0x2EB28D0
	private void AddLiftTopMessage(MessageInfo info) { }

	// RVA: 0x2EB29F8 Offset: 0x2EB29F8 VA: 0x2EB29F8
	private void ShowLiftTopMessage() { }

	// RVA: 0x2EB2D5C Offset: 0x2EB2D5C VA: 0x2EB2D5C Slot: 63
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EB2DE4 Offset: 0x2EB2DE4 VA: 0x2EB2DE4
	private void ResetChatPanel(bool recover) { }

	// RVA: 0x2EB2F44 Offset: 0x2EB2F44 VA: 0x2EB2F44
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2EB2FD8 Offset: 0x2EB2FD8 VA: 0x2EB2FD8
	private void <ShowLiftTopMessage>b__19_0() { }

	// RVA: 0x2EB3054 Offset: 0x2EB3054 VA: 0x2EB3054
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EB305C Offset: 0x2EB305C VA: 0x2EB305C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2EB3064 Offset: 0x2EB3064 VA: 0x2EB3064
	public void <>iFixBaseProxy_InitWidget(Transform P0) { }
}
