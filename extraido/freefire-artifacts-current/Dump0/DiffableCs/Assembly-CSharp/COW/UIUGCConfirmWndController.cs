// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCConfirmWndController : UIPopupWindowController // TypeDefIndex: 23659
{

	// Fields
	private UIUGCConfirmWndView m_View; // 0xF0
	private UIModelSceneEdit m_ModelSceneEdit; // 0xF8
	private SceneEditSlotInfo m_CurSlotInfo; // 0x100
	private EWorkshop.UnlockSlotCostType m_CostType; // 0x108
	private uint m_CostCnt; // 0x10C
	private uint m_CostItem; // 0x110

	// Methods

	// RVA: 0x40765B0 Offset: 0x40765B0 VA: 0x40765B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x407665C Offset: 0x407665C VA: 0x407665C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x407693C Offset: 0x407693C VA: 0x407693C
	public void SetViewData(SceneEditSlotInfo info) { }

	// RVA: 0x4076B00 Offset: 0x4076B00 VA: 0x4076B00
	private void UpdateLocText(string titleKey, string mainKey, string warnKey, string btnConfirmKey, string btnCancelKey) { }

	// RVA: 0x4076D34 Offset: 0x4076D34 VA: 0x4076D34
	private void ProcessOnUnlockSlot() { }

	// RVA: 0x4077210 Offset: 0x4077210 VA: 0x4077210
	private void OnBtnCancelClick() { }

	// RVA: 0x4077274 Offset: 0x4077274 VA: 0x4077274
	private void OnBtnApplyClick() { }

	// RVA: 0x40775C4 Offset: 0x40775C4 VA: 0x40775C4
	public void .ctor() { }

	// RVA: 0x40775CC Offset: 0x40775CC VA: 0x40775CC
	public void <>iFixBaseProxy_OnUIInit() { }
}
