// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRecSelectUploadPlanPopupController : UIPopupWindowController // TypeDefIndex: 23245
{

	// Fields
	private UIRecSelectUploadPlanPopupView m_View; // 0xF0
	private UIModelLoadout m_ModelLoadout; // 0xF8
	private uint m_SelectedPlanIndex; // 0x100
	private int m_PlanIndex; // 0x104
	private List<PlayerPlanItem> m_Plans; // 0x108

	// Methods

	// RVA: 0x3EBA2A4 Offset: 0x3EBA2A4 VA: 0x3EBA2A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EBA358 Offset: 0x3EBA358 VA: 0x3EBA358 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EBA67C Offset: 0x3EBA67C VA: 0x3EBA67C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EBA6E0 Offset: 0x3EBA6E0 VA: 0x3EBA6E0
	private PlayerPlanItem DeepCopyPlayerPlan(PlayerPlanItem source) { }

	// RVA: 0x3EBA980 Offset: 0x3EBA980 VA: 0x3EBA980
	public void SetViewData(int planIndex) { }

	// RVA: 0x3EBAFF4 Offset: 0x3EBAFF4 VA: 0x3EBAFF4
	private void OnClickUploadPlan(uint planID) { }

	// RVA: 0x3EBB144 Offset: 0x3EBB144 VA: 0x3EBB144
	private void OnClickConfirm() { }

	// RVA: 0x3EBB474 Offset: 0x3EBB474 VA: 0x3EBB474
	public void .ctor() { }

	// RVA: 0x3EBB500 Offset: 0x3EBB500 VA: 0x3EBB500
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EBB508 Offset: 0x3EBB508 VA: 0x3EBB508
	public void <>iFixBaseProxy_OnUIDestory() { }
}
