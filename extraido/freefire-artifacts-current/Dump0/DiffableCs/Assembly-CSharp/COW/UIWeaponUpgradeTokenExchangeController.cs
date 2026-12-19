// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWeaponUpgradeTokenExchangeController : UIPopupWindowController // TypeDefIndex: 23890
{

	// Fields
	private UIWeaponUpgradeTokenExchangeView m_View; // 0xF0
	private Action m_ConfirmAction; // 0xF8
	private Action m_CloseAction; // 0x100

	// Methods

	// RVA: 0x418AF08 Offset: 0x418AF08 VA: 0x418AF08
	public static ResourceID GetResourceID() { }

	// RVA: 0x418AFB4 Offset: 0x418AFB4 VA: 0x418AFB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x418B1E8 Offset: 0x418B1E8 VA: 0x418B1E8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x418B24C Offset: 0x418B24C VA: 0x418B24C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x418B2D4 Offset: 0x418B2D4 VA: 0x418B2D4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x418B338 Offset: 0x418B338 VA: 0x418B338
	public void SetViewData(List<BaseItemInfo> beforeItems, List<BaseItemInfo> afterItems) { }

	// RVA: 0x418B624 Offset: 0x418B624 VA: 0x418B624
	private void OnConversionBtnClick() { }

	// RVA: 0x418B6A0 Offset: 0x418B6A0 VA: 0x418B6A0
	public void SetConfirmCallback(Action action) { }

	// RVA: 0x418B710 Offset: 0x418B710 VA: 0x418B710
	public void SetCloseCallback(Action action) { }

	// RVA: 0x418B780 Offset: 0x418B780 VA: 0x418B780
	public void .ctor() { }

	// RVA: 0x418B788 Offset: 0x418B788 VA: 0x418B788
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x418B790 Offset: 0x418B790 VA: 0x418B790
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x418B798 Offset: 0x418B798 VA: 0x418B798
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x418B7A0 Offset: 0x418B7A0 VA: 0x418B7A0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
