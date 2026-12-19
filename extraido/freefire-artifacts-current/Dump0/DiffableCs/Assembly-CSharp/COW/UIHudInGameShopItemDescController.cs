// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInGameShopItemDescController : UIBaseController // TypeDefIndex: 21522
{

	// Fields
	private UIHudInGameShopItemDescView m_View; // 0xB0
	private List<UIHudInventoryTagController> m_TagCtrl; // 0xB8
	private UIHudWeaponPropertyListHelper m_PropertyListHelper; // 0xC0

	// Methods

	// RVA: 0x361A47C Offset: 0x361A47C VA: 0x361A47C
	public static ResourceID GetResourceID() { }

	// RVA: 0x361A530 Offset: 0x361A530 VA: 0x361A530 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x361A918 Offset: 0x361A918 VA: 0x361A918 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x361AC58 Offset: 0x361AC58 VA: 0x361AC58 Slot: 40
	public override void Hide() { }

	// RVA: 0x361ACCC Offset: 0x361ACCC VA: 0x361ACCC
	public void OnItemSelect(UiHudRangeshopSelectedContext datas) { }

	// RVA: 0x361AA70 Offset: 0x361AA70 VA: 0x361AA70
	private void ClearWeaponDetail(bool needClearItem) { }

	// RVA: 0x361B5F0 Offset: 0x361B5F0 VA: 0x361B5F0
	private void RefreshWeaponPropertyLayout() { }

	// RVA: 0x361B698 Offset: 0x361B698 VA: 0x361B698
	public void .ctor() { }

	// RVA: 0x361B750 Offset: 0x361B750 VA: 0x361B750
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x361B758 Offset: 0x361B758 VA: 0x361B758
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x361B760 Offset: 0x361B760 VA: 0x361B760
	public void <>iFixBaseProxy_Hide() { }
}
