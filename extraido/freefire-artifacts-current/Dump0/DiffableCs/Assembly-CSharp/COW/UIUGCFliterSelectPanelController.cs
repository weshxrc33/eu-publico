// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCFliterSelectPanelController : UIBaseController // TypeDefIndex: 23691
{

	// Fields
	private UIUGCFliterSelectPanelView m_View; // 0xB0
	private List<UGCFliterSelectTypeData> m_DataList; // 0xB8
	private List<UIUGCFliterSelectTypeController> m_ChildrenList; // 0xC0
	private int m_DefaultPaddingHeight; // 0xC8
	private Action m_MaskClickCallBack; // 0xD0
	private Action m_ConfirmClickCallBack; // 0xD8

	// Methods

	// RVA: 0x4093530 Offset: 0x4093530 VA: 0x4093530
	public static ResourceID GetResourceID() { }

	// RVA: 0x40935DC Offset: 0x40935DC VA: 0x40935DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4093928 Offset: 0x4093928 VA: 0x4093928 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x4093A40 Offset: 0x4093A40 VA: 0x4093A40
	public void SetViewData(List<UGCFliterSelectTypeData> list) { }

	// RVA: 0x40942D4 Offset: 0x40942D4 VA: 0x40942D4
	public void SetPanelDepth(int depth) { }

	// RVA: 0x4094628 Offset: 0x4094628 VA: 0x4094628
	private void OnFliterMaskClick() { }

	// RVA: 0x40946B4 Offset: 0x40946B4 VA: 0x40946B4
	private void OnFliterConfirmClick() { }

	// RVA: 0x4094740 Offset: 0x4094740 VA: 0x4094740
	public void RegisterCallBack(Action mask, Action confirm) { }

	// RVA: 0x40947D4 Offset: 0x40947D4 VA: 0x40947D4
	public List<uint> GetSelectItemID() { }

	// RVA: 0x4094CE0 Offset: 0x4094CE0 VA: 0x4094CE0
	public void RefreshSelectItemByID(List<uint> list) { }

	// RVA: 0x40939C0 Offset: 0x40939C0 VA: 0x40939C0
	public void RefreshView() { }

	// RVA: 0x409511C Offset: 0x409511C VA: 0x409511C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40951D4 Offset: 0x40951D4 VA: 0x40951D4
	private void <OnUIInit>b__7_0() { }

	// RVA: 0x4095474 Offset: 0x4095474 VA: 0x4095474
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x409547C Offset: 0x409547C VA: 0x409547C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
