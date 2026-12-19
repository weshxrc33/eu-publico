// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSDualActiveSkillPopWndController : UIBaseController // TypeDefIndex: 21294
{

	// Fields
	private UIHudCSDualActiveSkillPopWndView m_View; // 0xB0
	private GBBAGBLMGBH m_ChooseSkillMgr; // 0xB8
	private UIRoot m_UIRoot; // 0xC0
	private float m_EndTime; // 0xC8
	private bool m_NeedChangePos; // 0xCC
	private FKGIILELJIF m_PopoverPos; // 0xD0
	private bool m_SkillItemInited; // 0xD8
	private int m_SelectedNum; // 0xDC
	private UIHudChooseSkillSlotController m_ActiveSkill1Ctrl; // 0xE0
	private UIHudChooseSkillSlotController m_ActiveSkill2Ctrl; // 0xE8
	private List<UIHudChooseSkillCustomItemController> m_CustomCtrlList; // 0xF0
	private uint m_TipDelay; // 0xF8
	private int m_LastSelectedNum; // 0xFC
	private int m_CountDownDisplay; // 0x100

	// Methods

	// RVA: 0x34AC0D0 Offset: 0x34AC0D0 VA: 0x34AC0D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x34AC17C Offset: 0x34AC17C VA: 0x34AC17C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34ACE40 Offset: 0x34ACE40 VA: 0x34ACE40
	private void SetControlStatus(bool isEnable) { }

	// RVA: 0x34ACF74 Offset: 0x34ACF74 VA: 0x34ACF74 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34AC6C8 Offset: 0x34AC6C8 VA: 0x34AC6C8
	private void InitSkillDisplay() { }

	// RVA: 0x34AC954 Offset: 0x34AC954 VA: 0x34AC954
	private void InitData() { }

	// RVA: 0x34ACC44 Offset: 0x34ACC44 VA: 0x34ACC44
	private void CalculateHeightData() { }

	// RVA: 0x34AD0E4 Offset: 0x34AD0E4 VA: 0x34AD0E4
	private void ChooseCustom() { }

	// RVA: 0x34ACD84 Offset: 0x34ACD84 VA: 0x34ACD84
	private void UpdateScroll() { }

	// RVA: 0x34AD3E8 Offset: 0x34AD3E8 VA: 0x34AD3E8
	private void OpenPopover() { }

	// RVA: 0x34AD048 Offset: 0x34AD048 VA: 0x34AD048
	private void ClosePopover() { }

	// RVA: 0x34AD508 Offset: 0x34AD508 VA: 0x34AD508
	private void SetPopoverContent(uint skillID) { }

	// RVA: 0x34AD674 Offset: 0x34AD674 VA: 0x34AD674
	private void SetPopoverPos(Vector3 itemPos) { }

	// RVA: 0x34AD868 Offset: 0x34AD868 VA: 0x34AD868
	private void OnConfirmBtnClick() { }

	// RVA: 0x34ADA00 Offset: 0x34ADA00 VA: 0x34ADA00
	private void ShowTip() { }

	// RVA: 0x34ADBBC Offset: 0x34ADBBC VA: 0x34ADBBC
	private void Update() { }

	// RVA: 0x34ADD7C Offset: 0x34ADD7C VA: 0x34ADD7C Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x34ADF74 Offset: 0x34ADF74 VA: 0x34ADF74
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34AE00C Offset: 0x34AE00C VA: 0x34AE00C
	private void <ShowTip>b__27_0() { }

	// RVA: 0x34AE04C Offset: 0x34AE04C VA: 0x34AE04C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34AE054 Offset: 0x34AE054 VA: 0x34AE054
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21293
{

	// Fields
	public static readonly UIHudCSDualActiveSkillPopWndController.<>c <>9; // 0x0
	public static Action <>9__30_0; // 0x8
	public static Action <>9__30_1; // 0x10

	// Methods

	// RVA: 0x34AE05C Offset: 0x34AE05C VA: 0x34AE05C
	private static void .cctor() { }

	// RVA: 0x34AE0C0 Offset: 0x34AE0C0 VA: 0x34AE0C0
	public void .ctor() { }

	// RVA: 0x34AE0C8 Offset: 0x34AE0C8 VA: 0x34AE0C8
	internal void <SetControllerCursorEvent>b__30_0() { }

	// RVA: 0x34AE120 Offset: 0x34AE120 VA: 0x34AE120
	internal void <SetControllerCursorEvent>b__30_1() { }
}
