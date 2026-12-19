// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCabinWaitingWishItemController : UIBaseController // TypeDefIndex: 16103
{

	// Fields
	private UIHudCabinWaitingWishItemView m_View; // 0xB0
	private uint m_ItemId; // 0xB8
	private ItemStateInWishList m_WishState; // 0xBC
	private string m_CurrentItemName; // 0xC0
	private EventTypeModifyWishListSourceInGame m_State; // 0xC8

	// Methods

	// RVA: 0x1C2B354 Offset: 0x1C2B354 VA: 0x1C2B354
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C2B3F8 Offset: 0x1C2B3F8 VA: 0x1C2B3F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C2B68C Offset: 0x1C2B68C VA: 0x1C2B68C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C2B6E8 Offset: 0x1C2B6E8 VA: 0x1C2B6E8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C2B744 Offset: 0x1C2B744 VA: 0x1C2B744 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C2AB0C Offset: 0x1C2AB0C VA: 0x1C2AB0C
	public void SetState(EventTypeModifyWishListSourceInGame state) { }

	// RVA: 0x1C2AB6C Offset: 0x1C2AB6C VA: 0x1C2AB6C
	public void SetViewData(int index, uint itemID) { }

	// RVA: 0x1C2B7A0 Offset: 0x1C2B7A0 VA: 0x1C2B7A0
	private void HideAll() { }

	// RVA: 0x1C2B8E8 Offset: 0x1C2B8E8 VA: 0x1C2B8E8
	private void RefreshView() { }

	// RVA: 0x1C2BA24 Offset: 0x1C2BA24 VA: 0x1C2BA24
	private void OnBtnWishButtonClick() { }

	// RVA: 0x1C2B150 Offset: 0x1C2B150 VA: 0x1C2B150
	public void ResetAnimation() { }

	// RVA: 0x1C2C150 Offset: 0x1C2C150 VA: 0x1C2C150
	public void .ctor() { }

	// RVA: 0x1C2C1D8 Offset: 0x1C2C1D8 VA: 0x1C2C1D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C2C1E0 Offset: 0x1C2C1E0 VA: 0x1C2C1E0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C2C1E8 Offset: 0x1C2C1E8 VA: 0x1C2C1E8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C2C1F0 Offset: 0x1C2C1F0 VA: 0x1C2C1F0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
