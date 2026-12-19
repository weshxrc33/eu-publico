// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetSkillGridController : UIBaseController, IEasyList // TypeDefIndex: 22970
{

	// Fields
	private const int ALL_GRID_COLUMN = 1;
	private UIPetSkillScrollViewView m_View; // 0xB0
	private UIPetSkillItemController m_CurrentSkillItemCtrl; // 0xB8
	private List<PetSkillConfigInfo> m_NeedShowConfigList; // 0xC0
	private uint m_CurrentSelectedSkillID; // 0xC8

	// Methods

	// RVA: 0x3D5484C Offset: 0x3D5484C VA: 0x3D5484C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D548F8 Offset: 0x3D548F8 VA: 0x3D548F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D54B28 Offset: 0x3D54B28 VA: 0x3D54B28 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D54C48 Offset: 0x3D54C48 VA: 0x3D54C48 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D54DBC Offset: 0x3D54DBC VA: 0x3D54DBC
	public void SetSelectedSkillInfo(List<PetSkillConfigInfo> dataShowList) { }

	// RVA: 0x3D54EA4 Offset: 0x3D54EA4 VA: 0x3D54EA4
	private void ShowSkillList() { }

	// RVA: 0x3D55010 Offset: 0x3D55010 VA: 0x3D55010
	private void ShowSelectSkillList(bool showFlag) { }

	// RVA: 0x3D55088 Offset: 0x3D55088 VA: 0x3D55088
	public void ShowCurrentSelectedSkill(PetSkillConfigInfo data) { }

	// RVA: 0x3D552A4 Offset: 0x3D552A4 VA: 0x3D552A4
	public void OnClickMask() { }

	// RVA: 0x3D558E0 Offset: 0x3D558E0 VA: 0x3D558E0
	public void ShowNoItemTips(bool isUnlock) { }

	// RVA: 0x3D55A18 Offset: 0x3D55A18 VA: 0x3D55A18 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3D55AF8 Offset: 0x3D55AF8 VA: 0x3D55AF8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3D55B68 Offset: 0x3D55B68 VA: 0x3D55B68
	public void .ctor() { }

	// RVA: 0x3D55BF0 Offset: 0x3D55BF0 VA: 0x3D55BF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D55BF8 Offset: 0x3D55BF8 VA: 0x3D55BF8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D55C00 Offset: 0x3D55C00 VA: 0x3D55C00
	public void <>iFixBaseProxy_OnUIOpen() { }
}
