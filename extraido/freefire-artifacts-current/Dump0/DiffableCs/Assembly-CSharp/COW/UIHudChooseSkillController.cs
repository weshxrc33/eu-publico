// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudChooseSkillController : UIBaseController // TypeDefIndex: 21219
{

	// Fields
	private UIHudChooseSkillView m_View; // 0xB0
	private GBBAGBLMGBH m_ChooseSkillMgr; // 0xB8
	private UIRoot m_UIRoot; // 0xC0
	private float m_EndTime; // 0xC8
	private bool m_SkillItemInited; // 0xCC
	private int m_CurrentPage; // 0xD0
	private List<UIHudChooseSkillPresetItemController> m_PresetCtrlList; // 0xD8
	private List<UIHudChooseSkillCustomItemController> m_CustomCtrlList; // 0xE0
	private UIHudChooseSkillActiveSkillItemController m_ActiveSkill1Ctrl; // 0xE8
	private UIHudChooseSkillActiveSkillItemController m_ActiveSkill2Ctrl; // 0xF0
	private List<UIHudChooseSkillPassiveSkillItemController> m_PassiveSkillCtrlList; // 0xF8
	private bool m_NeedChangePos; // 0x100
	private FKGIILELJIF m_PopoverPos; // 0x108
	private HNKEFHNAKNL m_CSMatch; // 0x110

	// Methods

	// RVA: 0x34683F8 Offset: 0x34683F8 VA: 0x34683F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x34684A4 Offset: 0x34684A4 VA: 0x34684A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34695D8 Offset: 0x34695D8 VA: 0x34695D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x346963C Offset: 0x346963C VA: 0x346963C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3468D70 Offset: 0x3468D70 VA: 0x3468D70
	private void InitData() { }

	// RVA: 0x34696DC Offset: 0x34696DC VA: 0x34696DC
	private void ChoosePreset(uint presetId) { }

	// RVA: 0x34697C0 Offset: 0x34697C0 VA: 0x34697C0
	private void ChooseCustom(uint skillId1, uint skillId2) { }

	// RVA: 0x34699E0 Offset: 0x34699E0 VA: 0x34699E0
	private void RemovePassive(uint passiveSkillID) { }

	// RVA: 0x346954C Offset: 0x346954C VA: 0x346954C
	private void InitToggle() { }

	// RVA: 0x3469AC4 Offset: 0x3469AC4 VA: 0x3469AC4
	private void OnPresetToggleSelected() { }

	// RVA: 0x3469BE8 Offset: 0x3469BE8 VA: 0x3469BE8
	private void OnCustomToggleSelected() { }

	// RVA: 0x3469B28 Offset: 0x3469B28 VA: 0x3469B28
	private void OnToggleSwitched(int pageIndex) { }

	// RVA: 0x3468B18 Offset: 0x3468B18 VA: 0x3468B18
	private void InitSkillDisplay() { }

	// RVA: 0x3469C4C Offset: 0x3469C4C VA: 0x3469C4C
	private void ClosePopover() { }

	// RVA: 0x3469CC0 Offset: 0x3469CC0 VA: 0x3469CC0
	private void OpenPopover() { }

	// RVA: 0x3469DB4 Offset: 0x3469DB4 VA: 0x3469DB4
	private void SetPopoverContent(uint skillID) { }

	// RVA: 0x3469F20 Offset: 0x3469F20 VA: 0x3469F20
	private void SetPopoverPos(Vector3 itemPos) { }

	// RVA: 0x346A114 Offset: 0x346A114 VA: 0x346A114
	private void Update() { }

	// RVA: 0x346A240 Offset: 0x346A240 VA: 0x346A240
	public void .ctor() { }

	// RVA: 0x346A2D8 Offset: 0x346A2D8 VA: 0x346A2D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x346A2E0 Offset: 0x346A2E0 VA: 0x346A2E0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x346A2E8 Offset: 0x346A2E8 VA: 0x346A2E8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
