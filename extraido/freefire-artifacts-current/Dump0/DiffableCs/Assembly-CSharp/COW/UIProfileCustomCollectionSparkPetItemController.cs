// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionSparkPetItemController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 18357
{

	// Fields
	private UIProfileCustomCollectionSparkPetItemView m_View; // 0xD8
	private UIModelSparkPet m_ModelSparkPet; // 0xE0
	private UIModelProfileCustom m_ModelProfileCustom; // 0xE8

	// Methods

	// RVA: 0x2737154 Offset: 0x2737154 VA: 0x2737154
	public static ResourceID GetResourceID() { }

	// RVA: 0x2737208 Offset: 0x2737208 VA: 0x2737208 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27376C0 Offset: 0x27376C0 VA: 0x27376C0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27378B4 Offset: 0x27378B4 VA: 0x27378B4 Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x27379B0 Offset: 0x27379B0 VA: 0x27379B0
	private void RefreshSparkPetView(ProfileCustomSparkPetData proficienyData) { }

	// RVA: 0x273803C Offset: 0x273803C VA: 0x273803C
	private bool CanInteractSparkPet() { }

	// RVA: 0x2737DD8 Offset: 0x2737DD8 VA: 0x2737DD8
	private void SetSparkPetInteractionEnabled() { }

	// RVA: 0x27380E8 Offset: 0x27380E8 VA: 0x27380E8
	private void OnSparkPetDragStart(GameObject go) { }

	// RVA: 0x2738174 Offset: 0x2738174 VA: 0x2738174
	private bool IsHorizontalDragIntent() { }

	// RVA: 0x2738248 Offset: 0x2738248 VA: 0x2738248
	private void ShowSparkPetInactiveEquipTip() { }

	// RVA: 0x2738330 Offset: 0x2738330 VA: 0x2738330
	private void OnSparkPetItemClick() { }

	// RVA: 0x27383AC Offset: 0x27383AC VA: 0x27383AC Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2738468 Offset: 0x2738468 VA: 0x2738468 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2738568 Offset: 0x2738568 VA: 0x2738568
	private void RefreshSelfSparkPetData() { }

	// RVA: 0x2737D54 Offset: 0x2737D54 VA: 0x2737D54
	private int GetGradientTierIndex(uint loginDays) { }

	// RVA: 0x27386A4 Offset: 0x27386A4 VA: 0x27386A4 Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x273870C Offset: 0x273870C VA: 0x273870C Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x2738774 Offset: 0x2738774 VA: 0x2738774
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x27389B4 Offset: 0x27389B4 VA: 0x27389B4
	public void .ctor() { }

	// RVA: 0x2738A3C Offset: 0x2738A3C VA: 0x2738A3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2738A40 Offset: 0x2738A40 VA: 0x2738A40
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2738A48 Offset: 0x2738A48 VA: 0x2738A48
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }
}
