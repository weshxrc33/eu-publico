// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaLegendaryTokenProgressCompleteReminderController : UIPopupWindowController // TypeDefIndex: 20907
{

	// Fields
	private UIGachaLegendaryTokenProgressCompleteReminderView m_View; // 0xF0
	private UIModelGacha m_ModelGacha; // 0xF8
	private Action m_ContinueAction; // 0x100
	private uint m_ChestID; // 0x108
	private int m_ExtraIndex; // 0x10C
	private ExtraRewardDesc m_SuperPrizeItem; // 0x110
	private UIGachaLengendaryExtraListItemController m_LegendaryItemCtrl; // 0x118
	private UIGachaNB2ExtraListItemController m_NB2ItemCtrl; // 0x120
	private bool m_IsNB2; // 0x128

	// Methods

	// RVA: 0x32E2650 Offset: 0x32E2650 VA: 0x32E2650
	public static ResourceID GetResourceID() { }

	// RVA: 0x32E2704 Offset: 0x32E2704 VA: 0x32E2704 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32E29F0 Offset: 0x32E29F0 VA: 0x32E29F0
	private void OnContinueBtnClick() { }

	// RVA: 0x32E2A6C Offset: 0x32E2A6C VA: 0x32E2A6C
	private void OnClaimBtnClick() { }

	// RVA: 0x32E2B2C Offset: 0x32E2B2C VA: 0x32E2B2C
	public void SetViewData(uint chestID, Action continueAction, bool isNB2 = false) { }

	// RVA: 0x32E2DE0 Offset: 0x32E2DE0 VA: 0x32E2DE0
	private void RefreshSuperPrize() { }

	// RVA: 0x32E304C Offset: 0x32E304C VA: 0x32E304C
	public void .ctor() { }

	// RVA: 0x32E3054 Offset: 0x32E3054 VA: 0x32E3054
	public void <>iFixBaseProxy_OnUIInit() { }
}
