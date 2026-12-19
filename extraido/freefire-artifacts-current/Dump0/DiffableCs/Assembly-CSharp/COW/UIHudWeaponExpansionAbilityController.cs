// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWeaponExpansionAbilityController : UIBaseController // TypeDefIndex: 22271
{

	// Fields
	private UIHudWeaponExpansionAbilityView m_View; // 0xB0
	private readonly List<UIWeaponExpansionAbilityContentController> m_ContentControllers; // 0xB8

	// Methods

	// RVA: 0x3A02D44 Offset: 0x3A02D44 VA: 0x3A02D44
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A02DF0 Offset: 0x3A02DF0 VA: 0x3A02DF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A03054 Offset: 0x3A03054 VA: 0x3A03054 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3A03278 Offset: 0x3A03278 VA: 0x3A03278
	private void OnLocalPlayerInventoryOnHandChanged() { }

	// RVA: 0x3A03CE0 Offset: 0x3A03CE0 VA: 0x3A03CE0
	private void OnLocalPlayerEquippedInventoryDropped(LocalplayerInventoryDroppedContext ctx) { }

	// RVA: 0x3A0353C Offset: 0x3A0353C VA: 0x3A0353C
	private void HideAllDisplayedContent() { }

	// RVA: 0x3A03DC8 Offset: 0x3A03DC8 VA: 0x3A03DC8
	private bool CleanupMatchedContent(uint inventoryID) { }

	// RVA: 0x3A030C0 Offset: 0x3A030C0 VA: 0x3A030C0
	private void CleanupContent() { }

	// RVA: 0x3A04068 Offset: 0x3A04068 VA: 0x3A04068 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3A036D0 Offset: 0x3A036D0 VA: 0x3A036D0
	private void TryDisplayContent(uint inventoryID, CCOHCAFDGIB ability) { }

	// RVA: 0x3A04208 Offset: 0x3A04208 VA: 0x3A04208
	public void .ctor() { }

	// RVA: 0x3A042C0 Offset: 0x3A042C0 VA: 0x3A042C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A042C8 Offset: 0x3A042C8 VA: 0x3A042C8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3A042D0 Offset: 0x3A042D0 VA: 0x3A042D0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
