// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWolfTaskController : UIBaseController // TypeDefIndex: 22317
{

	// Fields
	private UIHudWolfTaskView m_View; // 0xB0
	private List<UIHudWolfTaskController.WolfTaskButton> m_ButtonList; // 0xB8
	private List<KIHBDHHLFGH> m_TaskList; // 0xC0
	private bool m_ButtonOpen; // 0xC8
	private float m_cdTime; // 0xCC
	private float m_tarTime; // 0xD0
	private bool m_Dead; // 0xD4

	// Methods

	// RVA: 0x3A31AD4 Offset: 0x3A31AD4 VA: 0x3A31AD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A31B80 Offset: 0x3A31B80 VA: 0x3A31B80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A3231C Offset: 0x3A3231C VA: 0x3A3231C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3A32558 Offset: 0x3A32558 VA: 0x3A32558 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3A32924 Offset: 0x3A32924 VA: 0x3A32924
	private void ToggleButtons() { }

	// RVA: 0x3A3200C Offset: 0x3A3200C VA: 0x3A3200C
	private void InitTaskButton(UIButton button, UISprite icon) { }

	// RVA: 0x3A32C6C Offset: 0x3A32C6C VA: 0x3A32C6C
	private void OnRoleChange(UiWerewolvesPlayerroleChangeContext ctx) { }

	// RVA: 0x3A325C4 Offset: 0x3A325C4 VA: 0x3A325C4
	private void OnRefreshWolfTask() { }

	// RVA: 0x3A32FDC Offset: 0x3A32FDC VA: 0x3A32FDC
	private int Cmp(KIHBDHHLFGH infoA, KIHBDHHLFGH infoB) { }

	// RVA: 0x3A33074 Offset: 0x3A33074 VA: 0x3A33074
	private void OnRefreshSkillCD(int value) { }

	// RVA: 0x3A33170 Offset: 0x3A33170 VA: 0x3A33170
	private void SetTaskCoolDown(bool value) { }

	// RVA: 0x3A33290 Offset: 0x3A33290 VA: 0x3A33290
	private void LateUpdate() { }

	// RVA: 0x3A33434 Offset: 0x3A33434 VA: 0x3A33434
	public UIButton GetTutorialBtn() { }

	// RVA: 0x3A334FC Offset: 0x3A334FC VA: 0x3A334FC
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x3A335C4 Offset: 0x3A335C4 VA: 0x3A335C4
	public void .ctor() { }

	// RVA: 0x3A336D0 Offset: 0x3A336D0 VA: 0x3A336D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A336D8 Offset: 0x3A336D8 VA: 0x3A336D8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x3A336E0 Offset: 0x3A336E0 VA: 0x3A336E0
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class WolfTaskButton // TypeDefIndex: 22316
{

	// Fields
	public UIButton button; // 0x10
	public UISprite icon; // 0x18
	public UITweener[] anim; // 0x20
	public KIHBDHHLFGH info; // 0x28

	// Methods

	// RVA: 0x3A336E8 Offset: 0x3A336E8 VA: 0x3A336E8
	public void OnButtonClick() { }

	// RVA: 0x3A32EA4 Offset: 0x3A32EA4 VA: 0x3A32EA4
	public void RefreshIcon() { }

	// RVA: 0x3A32C64 Offset: 0x3A32C64 VA: 0x3A32C64
	public void .ctor() { }
}
