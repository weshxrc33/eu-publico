// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLoadoutSupportBuffSlotController : UIBaseController // TypeDefIndex: 21603
{

	// Fields
	private UIHudLoadoutSupportBuffSlotView m_View; // 0xB0
	private int m_Index; // 0xB8
	private uint m_BuffDataID; // 0xBC
	private PFHEKNPJLFI m_CurState; // 0xC0
	private UIHudLoadoutSupportController m_ParentCtrl; // 0xC8
	private bool m_IsChoose; // 0xD0

	// Methods

	// RVA: 0x36AE3D4 Offset: 0x36AE3D4 VA: 0x36AE3D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x36AE488 Offset: 0x36AE488 VA: 0x36AE488 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36AE9F4 Offset: 0x36AE9F4 VA: 0x36AE9F4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x36AEB1C Offset: 0x36AEB1C VA: 0x36AEB1C
	public void InitData(int index) { }

	// RVA: 0x36AEDDC Offset: 0x36AEDDC VA: 0x36AEDDC
	private void OnBtnChooseClick() { }

	// RVA: 0x36AEEA4 Offset: 0x36AEEA4 VA: 0x36AEEA4
	public bool IsCanChoose() { }

	// RVA: 0x36AF208 Offset: 0x36AF208 VA: 0x36AF208
	public void SetChooseState(bool isChoose) { }

	// RVA: 0x36AF340 Offset: 0x36AF340 VA: 0x36AF340
	private void OnBtnCancelClick() { }

	// RVA: 0x36AF484 Offset: 0x36AF484 VA: 0x36AF484
	private void OnBtnUnlockClick() { }

	// RVA: 0x36AF748 Offset: 0x36AF748 VA: 0x36AF748
	private void OnLoadoutSupportSlotStateAllModified(uint playerID) { }

	// RVA: 0x36AFB44 Offset: 0x36AFB44 VA: 0x36AFB44
	private void OnLoadoutSupportSlotCacheBuffChanged(uint slotIndex) { }

	// RVA: 0x36AFEAC Offset: 0x36AFEAC VA: 0x36AFEAC
	private void OnPlayerMoneyChanged(int num) { }

	// RVA: 0x36AEC7C Offset: 0x36AEC7C VA: 0x36AEC7C
	private void Refresh() { }

	// RVA: 0x36B000C Offset: 0x36B000C VA: 0x36B000C
	private void RefreshState(PFHEKNPJLFI eState) { }

	// RVA: 0x36B00EC Offset: 0x36B00EC VA: 0x36B00EC
	private void RefreshFilledState() { }

	// RVA: 0x36AFF14 Offset: 0x36AFF14 VA: 0x36AFF14
	private void RefreshCanUnLockedState() { }

	// RVA: 0x36AF5A8 Offset: 0x36AF5A8 VA: 0x36AF5A8
	private bool CanUnlockSlot() { }

	// RVA: 0x36B02C8 Offset: 0x36B02C8 VA: 0x36B02C8
	public void .ctor() { }

	// RVA: 0x36B0350 Offset: 0x36B0350 VA: 0x36B0350
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36B0358 Offset: 0x36B0358 VA: 0x36B0358
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
