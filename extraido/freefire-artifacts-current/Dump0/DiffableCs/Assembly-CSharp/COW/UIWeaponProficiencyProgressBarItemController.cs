// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponProficiencyProgressBarItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23826
{

	// Fields
	private UIWeaponProficiencyProgressBarItemView m_View; // 0xB0
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0xB8
	private uint m_Level; // 0xC0
	private uint m_WeaponId; // 0xC4
	private UIStandardItemMiniController m_ItemCtrl; // 0xC8

	// Methods

	// RVA: 0x412D18C Offset: 0x412D18C VA: 0x412D18C
	public static ResourceID GetResourceID() { }

	// RVA: 0x412D238 Offset: 0x412D238 VA: 0x412D238 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x412D528 Offset: 0x412D528 VA: 0x412D528 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x412DA60 Offset: 0x412DA60 VA: 0x412DA60 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x412DAEC Offset: 0x412DAEC VA: 0x412DAEC
	public void SetLevel(uint level) { }

	// RVA: 0x412DB54 Offset: 0x412DB54 VA: 0x412DB54
	public void SetWeaponId(uint weaponId) { }

	// RVA: 0x412D5F4 Offset: 0x412D5F4 VA: 0x412D5F4
	public void RefreshView() { }

	// RVA: 0x412DBB4 Offset: 0x412DBB4 VA: 0x412DBB4
	private void RefreshItem() { }

	// RVA: 0x412DEC8 Offset: 0x412DEC8 VA: 0x412DEC8
	private EActivity.State GetRewardState() { }

	// RVA: 0x412DF8C Offset: 0x412DF8C VA: 0x412DF8C
	private void OnClickBtnAward() { }

	// RVA: 0x412E330 Offset: 0x412E330 VA: 0x412E330
	public void .ctor() { }

	// RVA: 0x412E3B8 Offset: 0x412E3B8 VA: 0x412E3B8
	public void <>iFixBaseProxy_OnUIInit() { }
}
