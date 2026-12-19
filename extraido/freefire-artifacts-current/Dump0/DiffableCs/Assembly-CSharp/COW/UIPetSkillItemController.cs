// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetSkillItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22971
{

	// Fields
	private UIpetSkillItemView m_View; // 0xB0
	private PetSkillConfigInfo skill_info; // 0xB8
	private CSSharedItemData inventoryItem; // 0xC0
	private const string PET_SELECT_SKILL_TAG = "PET_SKILL_SELECT_TAG";
	private int m_MinLevel; // 0xC8
	private int m_CurLevel; // 0xCC
	private int m_MaxLevel; // 0xD0
	private bool m_IsUnlock; // 0xD4
	private const string PET_SKILL_GUIDE = "PET_SKILL_GUIDE_{0}_{1}";
	private UICommonGuideController m_PetSkillGuide; // 0xD8

	// Methods

	// RVA: 0x3D55C08 Offset: 0x3D55C08 VA: 0x3D55C08 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3D55C64 Offset: 0x3D55C64 VA: 0x3D55C64
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D55D10 Offset: 0x3D55D10 VA: 0x3D55D10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D55F64 Offset: 0x3D55F64 VA: 0x3D55F64 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D56028 Offset: 0x3D56028 VA: 0x3D56028 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D5618C Offset: 0x3D5618C VA: 0x3D5618C
	private void SetEmptySkillInfo() { }

	// RVA: 0x3D5512C Offset: 0x3D5512C VA: 0x3D5512C
	public void RefreshViewData(PetSkillConfigInfo skillInfo) { }

	// RVA: 0x3D55374 Offset: 0x3D55374 VA: 0x3D55374
	public void RefreshData() { }

	// RVA: 0x3D564B8 Offset: 0x3D564B8 VA: 0x3D564B8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D562F4 Offset: 0x3D562F4 VA: 0x3D562F4
	private void CheckItemTipsState() { }

	// RVA: 0x3D5599C Offset: 0x3D5599C VA: 0x3D5599C
	public void ShowItemNoTips(bool isUnlock) { }

	// RVA: 0x3D56544 Offset: 0x3D56544 VA: 0x3D56544
	public void .ctor() { }

	// RVA: 0x3D565CC Offset: 0x3D565CC VA: 0x3D565CC
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3D56648 Offset: 0x3D56648 VA: 0x3D56648
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D56650 Offset: 0x3D56650 VA: 0x3D56650
	public void <>iFixBaseProxy_OnUIDestory() { }
}
