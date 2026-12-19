// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentTabItemController : UIBaseController, ITipsDelegate // TypeDefIndex: 22943
{

	// Fields
	private static Color selectArrowColor; // 0x0
	private static Color unselectArrowColor; // 0x10
	private UIPaymentTabItemView m_View; // 0xB0
	private List<UIPaymentSubTabItemController> m_SubTabList; // 0xB8
	private bool m_IsFolded; // 0xC0
	private bool m_IsSelected; // 0xC1
	private UIPaymentController.Tab m_Tab; // 0xC4
	private UIPaymentController.TabInfo m_TabInfo; // 0xC8

	// Methods

	// RVA: 0x3D3C048 Offset: 0x3D3C048 VA: 0x3D3C048
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D3C0F4 Offset: 0x3D3C0F4 VA: 0x3D3C0F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D3C3E4 Offset: 0x3D3C3E4 VA: 0x3D3C3E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D3C558 Offset: 0x3D3C558 VA: 0x3D3C558
	public void SetData(UIPaymentController.Tab tab, UIPaymentController.TabInfo info) { }

	// RVA: 0x3D3C8A8 Offset: 0x3D3C8A8 VA: 0x3D3C8A8
	private void CreateSubTab(UIPaymentController.Tab tab) { }

	// RVA: 0x3D3CCF4 Offset: 0x3D3CCF4 VA: 0x3D3CCF4
	public void SetSelected(bool selected) { }

	// RVA: 0x3D3D48C Offset: 0x3D3D48C VA: 0x3D3D48C
	public void SelectSubTab(int subTabIndex) { }

	// RVA: 0x3D3C808 Offset: 0x3D3C808 VA: 0x3D3C808
	private void SetRedDot(ETipsType type, int num) { }

	// RVA: 0x3D3D548 Offset: 0x3D3D548 VA: 0x3D3D548
	private void OnButtonClick() { }

	// RVA: 0x3D3CFD4 Offset: 0x3D3CFD4 VA: 0x3D3CFD4
	private void RefreshSubTabView() { }

	// RVA: 0x3D3D230 Offset: 0x3D3D230 VA: 0x3D3D230
	private void OnTabUnSelected() { }

	// RVA: 0x3D3D9C0 Offset: 0x3D3D9C0 VA: 0x3D3D9C0 Slot: 56
	private void COW.ITipsDelegate.OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x3D3B78C Offset: 0x3D3B78C VA: 0x3D3B78C
	public void OnSubTabClick(int subIndex) { }

	// RVA: 0x3D3DA84 Offset: 0x3D3DA84 VA: 0x3D3DA84
	public void .ctor() { }

	// RVA: 0x3D3DB48 Offset: 0x3D3DB48 VA: 0x3D3DB48
	private static void .cctor() { }

	// RVA: 0x3D3DBA4 Offset: 0x3D3DBA4 VA: 0x3D3DBA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D3DBAC Offset: 0x3D3DBAC VA: 0x3D3DBAC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
