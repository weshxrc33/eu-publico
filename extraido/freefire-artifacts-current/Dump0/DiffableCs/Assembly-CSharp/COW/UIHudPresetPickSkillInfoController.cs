// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPresetPickSkillInfoController : UIBaseController // TypeDefIndex: 21840
{

	// Fields
	private UIHudPresetPickSkillInfoView m_View; // 0xB0
	private List<Transform> m_SkillItemPosList; // 0xB8
	private List<UIHudPresetPickSkillItemController> m_SkillItemCtrlList; // 0xC0
	private UIHudPresetPickSkillItemController m_PetSkillItemCtrl; // 0xC8

	// Methods

	// RVA: 0x38096CC Offset: 0x38096CC VA: 0x38096CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3809780 Offset: 0x3809780 VA: 0x3809780 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3809BA4 Offset: 0x3809BA4 VA: 0x3809BA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3809D30 Offset: 0x3809D30 VA: 0x3809D30
	public void SetEmptyView() { }

	[IDTag(0)]
	// RVA: 0x3804A68 Offset: 0x3804A68 VA: 0x3804A68
	public void SetViewData(HMGPJFPFGNN playerID) { }

	[IDTag(1)]
	// RVA: 0x380914C Offset: 0x380914C VA: 0x380914C
	public void SetViewData(OKBKFALAHHF presetInfo) { }

	// RVA: 0x3809D90 Offset: 0x3809D90 VA: 0x3809D90
	public void InitSkillCtrls() { }

	// RVA: 0x380A6D0 Offset: 0x380A6D0 VA: 0x380A6D0
	public void .ctor() { }

	// RVA: 0x380A758 Offset: 0x380A758 VA: 0x380A758
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x380A760 Offset: 0x380A760 VA: 0x380A760
	public void <>iFixBaseProxy_OnUIDestory() { }
}
