// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCGameModeStyle2MapPickWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23703
{

	// Fields
	private UIUGCGameModeStyle2MapPickWndView m_View; // 0xF0
	private WorkshopUGCOpeningInfoDesc m_WorkshopUGCOpeningInfoDesc; // 0xF8
	private List<string> m_SelectWorkshopCodes; // 0x100
	private List<string> m_InitialWorkshopCodes; // 0x108
	private UIModelMapOpeningInfo m_Model; // 0x110
	private List<UIUGCGameModeStyle2MapPickItemController> m_PickItemCtrls; // 0x118
	public List<int> Tags; // 0x120
	private bool m_dirty; // 0x128
	private EUGCScene m_src; // 0x12C
	private Action<string> m_NotifyWndConfirm; // 0x130

	// Methods

	// RVA: 0x409EF84 Offset: 0x409EF84 VA: 0x409EF84
	public static ResourceID GetResourceID() { }

	// RVA: 0x409F030 Offset: 0x409F030 VA: 0x409F030 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x409F37C Offset: 0x409F37C VA: 0x409F37C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x409F544 Offset: 0x409F544 VA: 0x409F544
	private void InitView() { }

	// RVA: 0x409F88C Offset: 0x409F88C VA: 0x409F88C
	public void SetData(WorkshopUGCOpeningInfoDesc desc, Action<string> action, EUGCScene src = 0) { }

	// RVA: 0x409FA08 Offset: 0x409FA08 VA: 0x409FA08
	private bool IsPickAll() { }

	// RVA: 0x409FAAC Offset: 0x409FAAC VA: 0x409FAAC
	private void OnBtnSelectAll() { }

	// RVA: 0x409FD48 Offset: 0x409FD48 VA: 0x409FD48
	private void OnClickConfirm() { }

	// RVA: 0x409E9E4 Offset: 0x409E9E4 VA: 0x409E9E4
	public void OnItemSelect(bool select, string code) { }

	// RVA: 0x40A00F4 Offset: 0x40A00F4 VA: 0x40A00F4
	public void SaveAll() { }

	// RVA: 0x409F3E8 Offset: 0x409F3E8 VA: 0x409F3E8
	public void InitCloseUI() { }

	// RVA: 0x40A0278 Offset: 0x40A0278 VA: 0x40A0278
	private void OnMyClose() { }

	// RVA: 0x40A0418 Offset: 0x40A0418 VA: 0x40A0418 Slot: 79
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40A047C Offset: 0x40A047C VA: 0x40A047C Slot: 78
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40A04FC Offset: 0x40A04FC VA: 0x40A04FC
	public void .ctor() { }

	// RVA: 0x40A0654 Offset: 0x40A0654 VA: 0x40A0654
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40A065C Offset: 0x40A065C VA: 0x40A065C
	public void <>iFixBaseProxy_OnUIOpen() { }
}
