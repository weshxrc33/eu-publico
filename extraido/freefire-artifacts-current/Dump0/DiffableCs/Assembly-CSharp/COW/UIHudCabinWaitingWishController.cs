// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCabinWaitingWishController : UIBaseController // TypeDefIndex: 16102
{

	// Fields
	private UIHudCabinWaitingWishView m_View; // 0xB0
	private readonly List<UIHudCabinWaitingWishItemController> m_HudCabinWaitingWishItemController; // 0xB8
	private uint m_PlayerID; // 0xC0
	private EventTypeModifyWishListSourceInGame m_State; // 0xC4

	// Methods

	// RVA: 0x1C2A038 Offset: 0x1C2A038 VA: 0x1C2A038
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C2A0DC Offset: 0x1C2A0DC VA: 0x1C2A0DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C2A370 Offset: 0x1C2A370 VA: 0x1C2A370 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C2A3CC Offset: 0x1C2A3CC VA: 0x1C2A3CC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C2A470 Offset: 0x1C2A470 VA: 0x1C2A470 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C2A514 Offset: 0x1C2A514 VA: 0x1C2A514
	public void SetViewData(uint playerID, EventTypeModifyWishListSourceInGame state) { }

	// RVA: 0x1C2A790 Offset: 0x1C2A790 VA: 0x1C2A790
	public void OnWishListGet(UiHudShowCabinwaitingWishContext ctx) { }

	// RVA: 0x1C2AF38 Offset: 0x1C2AF38 VA: 0x1C2AF38 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1C2B274 Offset: 0x1C2B274 VA: 0x1C2B274
	public void .ctor() { }

	// RVA: 0x1C2B32C Offset: 0x1C2B32C VA: 0x1C2B32C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C2B334 Offset: 0x1C2B334 VA: 0x1C2B334
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C2B33C Offset: 0x1C2B33C VA: 0x1C2B33C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C2B344 Offset: 0x1C2B344 VA: 0x1C2B344
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1C2B34C Offset: 0x1C2B34C VA: 0x1C2B34C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
