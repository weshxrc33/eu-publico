// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionWeaponSkinItemController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 18366
{

	// Fields
	private UIProfileCustomCollectionWeaponSkinItemView m_View; // 0xD8
	private WeaponSkinBaseInfo m_Data; // 0xE0
	private ResourceID m_LastSetSprite; // 0xE8
	private bool m_IsIconReady; // 0xEC

	// Methods

	// RVA: 0x273E1C4 Offset: 0x273E1C4 VA: 0x273E1C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x273E4FC Offset: 0x273E4FC VA: 0x273E4FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x273E5A8 Offset: 0x273E5A8 VA: 0x273E5A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x273E60C Offset: 0x273E60C VA: 0x273E60C Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x273EBC4 Offset: 0x273EBC4 VA: 0x273EBC4
	private void SetWeaponSprite() { }

	// RVA: 0x273F460 Offset: 0x273F460 VA: 0x273F460 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x273F5B8 Offset: 0x273F5B8 VA: 0x273F5B8 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x273F644 Offset: 0x273F644 VA: 0x273F644 Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x273F6AC Offset: 0x273F6AC VA: 0x273F6AC Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x273F714 Offset: 0x273F714 VA: 0x273F714 Slot: 61
	protected override void CaclulateItemOffset() { }

	// RVA: 0x273F800 Offset: 0x273F800 VA: 0x273F800
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x273FA40 Offset: 0x273FA40 VA: 0x273FA40
	public void .ctor() { }

	// RVA: 0x273FACC Offset: 0x273FACC VA: 0x273FACC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x273FAD0 Offset: 0x273FAD0 VA: 0x273FAD0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x273FAD8 Offset: 0x273FAD8 VA: 0x273FAD8
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }

	// RVA: 0x273FADC Offset: 0x273FADC VA: 0x273FADC
	public void <>iFixBaseProxy_CaclulateItemOffset() { }
}
