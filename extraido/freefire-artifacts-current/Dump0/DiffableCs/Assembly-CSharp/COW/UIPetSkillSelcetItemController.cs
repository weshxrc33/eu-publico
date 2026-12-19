// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetSkillSelcetItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22972
{

	// Fields
	private UIpetSelectSkillItemView m_View; // 0xC8
	private PetSkillConfigInfo skill_info; // 0xD0
	private CSSharedItemData inventoryItem; // 0xD8
	private uint CurrentSelectedSkillID; // 0xE0

	// Methods

	// RVA: 0x3D56658 Offset: 0x3D56658 VA: 0x3D56658
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D56704 Offset: 0x3D56704 VA: 0x3D56704 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D569A0 Offset: 0x3D569A0 VA: 0x3D569A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D56A64 Offset: 0x3D56A64 VA: 0x3D56A64 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D56AE4 Offset: 0x3D56AE4 VA: 0x3D56AE4
	private void SelectCurrentSkill() { }

	// RVA: 0x3D56C00 Offset: 0x3D56C00 VA: 0x3D56C00
	private void SelectSkill() { }

	// RVA: 0x3D56D04 Offset: 0x3D56D04 VA: 0x3D56D04 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3D56E64 Offset: 0x3D56E64 VA: 0x3D56E64
	public void RefreshData() { }

	// RVA: 0x3D57310 Offset: 0x3D57310 VA: 0x3D57310 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D57264 Offset: 0x3D57264 VA: 0x3D57264
	private void SetSelectedSkillView() { }

	// RVA: 0x3D5739C Offset: 0x3D5739C VA: 0x3D5739C
	public void .ctor() { }

	// RVA: 0x3D573A4 Offset: 0x3D573A4 VA: 0x3D573A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D573AC Offset: 0x3D573AC VA: 0x3D573AC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
