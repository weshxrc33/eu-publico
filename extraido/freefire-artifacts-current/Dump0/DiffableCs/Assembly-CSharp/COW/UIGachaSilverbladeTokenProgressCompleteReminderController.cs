// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaSilverbladeTokenProgressCompleteReminderController : UIPopupWindowController // TypeDefIndex: 20795
{

	// Fields
	private UIGachaSilverbladeTokenProgressCompleteReminderView m_View; // 0xF0
	private UIModelGacha m_ModelGacha; // 0xF8
	private Action m_ContinueAction; // 0x100
	private uint m_ChestID; // 0x108
	private int m_ExtraIndex; // 0x10C
	private ExtraRewardDesc m_SuperPrizeItem; // 0x110
	private bool m_IsCloseByContinue; // 0x118

	// Methods

	// RVA: 0x3274898 Offset: 0x3274898 VA: 0x3274898
	public static ResourceID GetResourceID() { }

	// RVA: 0x327494C Offset: 0x327494C VA: 0x327494C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3274C88 Offset: 0x3274C88 VA: 0x3274C88
	private void OnContinueBtnClick() { }

	// RVA: 0x3274D0C Offset: 0x3274D0C VA: 0x3274D0C
	private void OnClaimBtnClick() { }

	// RVA: 0x3274DCC Offset: 0x3274DCC VA: 0x3274DCC
	public void SetViewData(uint chestID, Action continueAction) { }

	// RVA: 0x3275100 Offset: 0x3275100 VA: 0x3275100 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3275078 Offset: 0x3275078 VA: 0x3275078
	private void SetCDNBG() { }

	// RVA: 0x32751D4 Offset: 0x32751D4 VA: 0x32751D4
	public void .ctor() { }

	// RVA: 0x32751DC Offset: 0x32751DC VA: 0x32751DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32751E4 Offset: 0x32751E4 VA: 0x32751E4
	public void <>iFixBaseProxy_OnUIClose() { }
}
