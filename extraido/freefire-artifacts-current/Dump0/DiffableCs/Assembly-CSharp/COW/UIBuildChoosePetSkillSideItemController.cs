// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildChoosePetSkillSideItemController : UIBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 19937
{

	// Fields
	private uint m_SourceSkillID; // 0xAC
	private uint m_MaxPetLevel; // 0xB0
	private bool m_BuyPetWaitStoreRes; // 0xB4
	private int m_Index; // 0xB8
	private PetInfo m_PetInfo; // 0xC0
	private UIBuildChoosePetSkillSideItemView m_View; // 0xC8
	private UIPetSkillSlotController m_SlotCtrl; // 0xD0
	private UIModelPet m_ModelPet; // 0xD8
	private UIModelLoadout m_ModelLoadout; // 0xE0
	private bool m_IsCSBPMode; // 0xE8

	// Properties
	public bool IsCSBPMode { get; set; }

	// Methods

	// RVA: 0x2E56338 Offset: 0x2E56338 VA: 0x2E56338
	public bool get_IsCSBPMode() { }

	// RVA: 0x2E54D34 Offset: 0x2E54D34 VA: 0x2E54D34
	public void set_IsCSBPMode(bool value) { }

	// RVA: 0x2E56398 Offset: 0x2E56398 VA: 0x2E56398 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E567DC Offset: 0x2E567DC VA: 0x2E567DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E56840 Offset: 0x2E56840 VA: 0x2E56840
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E568EC Offset: 0x2E568EC VA: 0x2E568EC
	private void OnBuyBtnClick() { }

	// RVA: 0x2E569C0 Offset: 0x2E569C0 VA: 0x2E569C0
	private void OnItemBtnSelected() { }

	// RVA: 0x2E56F14 Offset: 0x2E56F14 VA: 0x2E56F14
	private void SetViewData(object data, int data_index) { }

	// RVA: 0x2E54D9C Offset: 0x2E54D9C VA: 0x2E54D9C
	public void SetLockAndEquip() { }

	// RVA: 0x2E5747C Offset: 0x2E5747C VA: 0x2E5747C
	private void BuyPet() { }

	// RVA: 0x2E55E64 Offset: 0x2E55E64 VA: 0x2E55E64
	public void SetBaseDepth(int depth) { }

	// RVA: 0x2E578C4 Offset: 0x2E578C4 VA: 0x2E578C4 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2E57958 Offset: 0x2E57958 VA: 0x2E57958 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2E579F0 Offset: 0x2E579F0 VA: 0x2E579F0 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2E57A6C Offset: 0x2E57A6C VA: 0x2E57A6C Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E57AF8 Offset: 0x2E57AF8 VA: 0x2E57AF8 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E57BBC Offset: 0x2E57BBC VA: 0x2E57BBC
	public void .ctor() { }

	// RVA: 0x2E57C54 Offset: 0x2E57C54 VA: 0x2E57C54
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E57C5C Offset: 0x2E57C5C VA: 0x2E57C5C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
