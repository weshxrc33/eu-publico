// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditItemAttributeCustomEventItemController : UIBaseController // TypeDefIndex: 18665
{

	// Fields
	private UISceneEditItemAttributeEventClipItemView m_View; // 0xB0
	protected UIPopMenuSmallControler m_EventPopMenu; // 0xB8
	protected List<PopMenuData> mPopMenuDataList; // 0xC0
	private CustomEventReader m_EventData; // 0xC8

	// Properties
	public CustomEventReader EventData { get; }

	// Methods

	// RVA: 0x2865668 Offset: 0x2865668 VA: 0x2865668
	public CustomEventReader get_EventData() { }

	// RVA: 0x28656C8 Offset: 0x28656C8 VA: 0x28656C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x286577C Offset: 0x286577C VA: 0x286577C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2865BFC Offset: 0x2865BFC VA: 0x2865BFC
	public void SetViewData(int idx, UGCVarValueDataV2 eventData) { }

	// RVA: 0x286665C Offset: 0x286665C VA: 0x286665C
	private void OnRemoveClick() { }

	// RVA: 0x2866728 Offset: 0x2866728 VA: 0x2866728
	private void OnJumpClick() { }

	// RVA: 0x2865F84 Offset: 0x2865F84 VA: 0x2865F84
	protected void RefreshLeftFilterPopMenu() { }

	// RVA: 0x2866834 Offset: 0x2866834 VA: 0x2866834 Slot: 56
	protected virtual void OnTrackPopMenuSelected(object value) { }

	// RVA: 0x2866BF0 Offset: 0x2866BF0 VA: 0x2866BF0
	public void .ctor() { }

	// RVA: 0x2866CA8 Offset: 0x2866CA8 VA: 0x2866CA8
	public void <>iFixBaseProxy_OnUIInit() { }
}
