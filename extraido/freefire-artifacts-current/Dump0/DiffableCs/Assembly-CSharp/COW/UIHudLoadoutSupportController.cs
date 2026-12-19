// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLoadoutSupportController : UIBaseController // TypeDefIndex: 21604
{

	// Fields
	private UIHudLoadoutSupportView m_View; // 0xB0
	private List<UIHudLoadoutSupportBuffItemController> m_BuffItemControllerList; // 0xB8
	private List<UIHudLoadoutSupportBuffSlotController> m_BuffSlotControllerList; // 0xC0
	private int m_CurChooseSlotIndex; // 0xC8
	private uint m_CurChooseBuffDataID; // 0xCC

	// Methods

	// RVA: 0x36B0360 Offset: 0x36B0360 VA: 0x36B0360
	public static ResourceID GetResourceID() { }

	// RVA: 0x36B0414 Offset: 0x36B0414 VA: 0x36B0414 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36B116C Offset: 0x36B116C VA: 0x36B116C Slot: 39
	public override void Show() { }

	// RVA: 0x36B17A0 Offset: 0x36B17A0 VA: 0x36B17A0 Slot: 40
	public override void Hide() { }

	// RVA: 0x36B1650 Offset: 0x36B1650 VA: 0x36B1650
	private void SetRightInputCheckUpperPanel(bool b) { }

	// RVA: 0x36B093C Offset: 0x36B093C VA: 0x36B093C
	private void InitBuffItems() { }

	// RVA: 0x36B0CA8 Offset: 0x36B0CA8 VA: 0x36B0CA8
	private void InitBuffSlots() { }

	// RVA: 0x36B1968 Offset: 0x36B1968 VA: 0x36B1968
	private void OnLoadoutSupportSlotStateAllModified(uint playerID) { }

	// RVA: 0x36B1AB8 Offset: 0x36B1AB8 VA: 0x36B1AB8
	private void OnLoadoutSupportSlotCacheBuffChanged(uint slotIndex) { }

	// RVA: 0x36B0FD0 Offset: 0x36B0FD0 VA: 0x36B0FD0
	private void OnTokenChanged(int data) { }

	// RVA: 0x36B1B3C Offset: 0x36B1B3C VA: 0x36B1B3C
	private void RefreshLabelBuffDesc(uint buffDataId) { }

	// RVA: 0x36B1488 Offset: 0x36B1488 VA: 0x36B1488
	private void DoAutoChooseDefaultSlot() { }

	// RVA: 0x36AFCDC Offset: 0x36AFCDC VA: 0x36AFCDC
	public void DoAutoChooseNextSlot() { }

	// RVA: 0x36AEF28 Offset: 0x36AEF28 VA: 0x36AEF28
	public void OnChooseSlot(int slotIndex) { }

	// RVA: 0x36ADEBC Offset: 0x36ADEBC VA: 0x36ADEBC
	public void OnChooseBuffItem(uint buffDataId, bool needModifyCache = true) { }

	// RVA: 0x36B1CAC Offset: 0x36B1CAC VA: 0x36B1CAC
	private void OnLoadoutSupportForceFinish() { }

	// RVA: 0x36B1D28 Offset: 0x36B1D28 VA: 0x36B1D28
	private void OnBtnCloseClick() { }

	// RVA: 0x36AF990 Offset: 0x36AF990 VA: 0x36AF990
	public bool IsBuffTeammateActivationState(uint buffDataID) { }

	// RVA: 0x36B1E70 Offset: 0x36B1E70 VA: 0x36B1E70
	public void .ctor() { }

	// RVA: 0x36B1F08 Offset: 0x36B1F08 VA: 0x36B1F08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36B1F10 Offset: 0x36B1F10 VA: 0x36B1F10
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x36B1F18 Offset: 0x36B1F18 VA: 0x36B1F18
	public void <>iFixBaseProxy_Hide() { }
}
