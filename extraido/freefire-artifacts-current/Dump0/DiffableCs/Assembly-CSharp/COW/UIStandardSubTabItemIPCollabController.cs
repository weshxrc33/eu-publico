// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardSubTabItemIPCollabController : UIStandardSubTabItemRemakeController, IUIModelDataChangeObserver // TypeDefIndex: 17222
{

	// Fields
	private UIModelIPCollab m_ModelIPCollab; // 0xE0
	private UIModelInventory m_ModelInventory; // 0xE8

	// Methods

	// RVA: 0x214974C Offset: 0x214974C VA: 0x214974C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2149800 Offset: 0x2149800 VA: 0x2149800 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2149910 Offset: 0x2149910 VA: 0x2149910 Slot: 59
	public override void CheckTagState() { }

	// RVA: 0x2149FCC Offset: 0x2149FCC VA: 0x2149FCC Slot: 60
	public override void CheckTipButton() { }

	// RVA: 0x21499E4 Offset: 0x21499E4 VA: 0x21499E4
	private void RefreshNumberLabel(uint iPCollabID) { }

	// RVA: 0x214A2C0 Offset: 0x214A2C0 VA: 0x214A2C0
	public void SetSelectNumberLabel(string number) { }

	// RVA: 0x214A0A0 Offset: 0x214A0A0 VA: 0x214A0A0
	private void RefreshRedPoint(uint IPCollabID) { }

	// RVA: 0x214A468 Offset: 0x214A468 VA: 0x214A468 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x214A4CC Offset: 0x214A4CC VA: 0x214A4CC Slot: 61
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x214A6E4 Offset: 0x214A6E4 VA: 0x214A6E4 Slot: 62
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x214A770 Offset: 0x214A770 VA: 0x214A770
	public void .ctor() { }

	// RVA: 0x214A778 Offset: 0x214A778 VA: 0x214A778
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x214A780 Offset: 0x214A780 VA: 0x214A780
	public void <>iFixBaseProxy_CheckTagState() { }

	// RVA: 0x214A788 Offset: 0x214A788 VA: 0x214A788
	public void <>iFixBaseProxy_CheckTipButton() { }

	// RVA: 0x214A790 Offset: 0x214A790 VA: 0x214A790
	public void <>iFixBaseProxy_OnUIDestory() { }
}
