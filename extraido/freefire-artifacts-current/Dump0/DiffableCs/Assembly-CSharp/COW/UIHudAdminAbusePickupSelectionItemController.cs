// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbusePickupSelectionItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 15802
{

	// Fields
	private UIHudInGameShopItemViewExt m_View; // 0xB0
	private PIGKOBJBJMP m_Config; // 0xB8
	public Action<PIGKOBJBJMP> OnClicked; // 0xC0

	// Methods

	// RVA: 0x1AE7368 Offset: 0x1AE7368 VA: 0x1AE7368
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AE740C Offset: 0x1AE740C VA: 0x1AE740C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AE7654 Offset: 0x1AE7654 VA: 0x1AE7654
	public void SetData(PIGKOBJBJMP config, bool selected) { }

	// RVA: 0x1AE7814 Offset: 0x1AE7814 VA: 0x1AE7814
	private void OnItemClick() { }

	// RVA: 0x1AE686C Offset: 0x1AE686C VA: 0x1AE686C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1AE6B34 Offset: 0x1AE6B34 VA: 0x1AE6B34 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1AE6F48 Offset: 0x1AE6F48 VA: 0x1AE6F48 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1AE7890 Offset: 0x1AE7890 VA: 0x1AE7890
	public void .ctor() { }

	// RVA: 0x1AE7918 Offset: 0x1AE7918 VA: 0x1AE7918
	public void <>iFixBaseProxy_OnUIInit() { }
}
