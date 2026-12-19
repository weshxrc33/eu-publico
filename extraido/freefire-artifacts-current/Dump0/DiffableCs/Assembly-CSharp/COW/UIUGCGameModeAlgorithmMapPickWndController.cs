// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCGameModeAlgorithmMapPickWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23697
{

	// Fields
	private UIUGCGameModeAlgorithmMapPickWndView m_View; // 0xF0
	private WorkshopUGCOpeningInfoDesc m_WorkshopUGCOpeningInfoDesc; // 0xF8
	private List<string> m_SelectWorkshopCodes; // 0x100
	private List<string> m_InitialWorkshopCodes; // 0x108
	private UIModelMapOpeningInfo m_Model; // 0x110
	private List<UIUGCGameModeAlgorithmMapPickItemController> m_PickItemCtrls; // 0x118
	public List<int> Tags; // 0x120
	private bool m_dirty; // 0x128
	private EUGCScene m_src; // 0x12C
	private Action<string> m_NotifyWndConfirm; // 0x130

	// Methods

	// RVA: 0x40976AC Offset: 0x40976AC VA: 0x40976AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4097758 Offset: 0x4097758 VA: 0x4097758 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4097AA4 Offset: 0x4097AA4 VA: 0x4097AA4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4097C6C Offset: 0x4097C6C VA: 0x4097C6C
	private void InitView() { }

	// RVA: 0x409804C Offset: 0x409804C VA: 0x409804C
	public void SetData(WorkshopUGCOpeningInfoDesc desc, Action<string> action, EUGCScene src = 0) { }

	// RVA: 0x40981C8 Offset: 0x40981C8 VA: 0x40981C8
	private bool IsPickAll() { }

	// RVA: 0x4098288 Offset: 0x4098288 VA: 0x4098288
	private void OnBtnSelectAll() { }

	// RVA: 0x4098524 Offset: 0x4098524 VA: 0x4098524
	private void OnClickConfirm() { }

	// RVA: 0x40972EC Offset: 0x40972EC VA: 0x40972EC
	public void OnItemSelect(bool select, string code) { }

	// RVA: 0x4098910 Offset: 0x4098910 VA: 0x4098910
	public void SaveAll() { }

	// RVA: 0x4097B10 Offset: 0x4097B10 VA: 0x4097B10
	public void InitCloseUI() { }

	// RVA: 0x4098A94 Offset: 0x4098A94 VA: 0x4098A94
	private void OnMyClose() { }

	// RVA: 0x4098C6C Offset: 0x4098C6C VA: 0x4098C6C Slot: 79
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4098CD0 Offset: 0x4098CD0 VA: 0x4098CD0 Slot: 78
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4098D50 Offset: 0x4098D50 VA: 0x4098D50
	public void .ctor() { }

	// RVA: 0x4098EA8 Offset: 0x4098EA8 VA: 0x4098EA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4098EB0 Offset: 0x4098EB0 VA: 0x4098EB0
	public void <>iFixBaseProxy_OnUIOpen() { }
}
