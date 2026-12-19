// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInvUpgradeToggleBtnsController : UIBaseController // TypeDefIndex: 17384
{

	// Fields
	private const string TUTORIAL_UPGRADE_TAB_MAX_SHOW_COUNT = "TUTORIAL_UPGRADE_TAB_MAX_SHOW_COUNT";
	private UIHudInvUpgradeToggleBtnsView m_View; // 0xB0
	private Action m_LeftToggleCallback; // 0xB8
	private Action m_RightToggleCallback; // 0xC0
	private bool m_HasShowTutorial; // 0xC8

	// Methods

	// RVA: 0x222F3F0 Offset: 0x222F3F0 VA: 0x222F3F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x222F4A4 Offset: 0x222F4A4 VA: 0x222F4A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x222F770 Offset: 0x222F770 VA: 0x222F770
	public void CheckAndShowTutorial() { }

	// RVA: 0x222FA20 Offset: 0x222FA20 VA: 0x222FA20
	private void OnLeftToggleClick() { }

	// RVA: 0x222FA9C Offset: 0x222FA9C VA: 0x222FA9C
	private void OnRightToggleClick() { }

	// RVA: 0x222FBC0 Offset: 0x222FBC0 VA: 0x222FBC0
	public void SelectToggle(bool weaponTab) { }

	// RVA: 0x222FCC8 Offset: 0x222FCC8 VA: 0x222FCC8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x222FD4C Offset: 0x222FD4C VA: 0x222FD4C
	public void SetLeftToggleCallback(Action callback) { }

	// RVA: 0x222FDBC Offset: 0x222FDBC VA: 0x222FDBC
	public void SetRightToggleCallback(Action callback) { }

	// RVA: 0x222FE2C Offset: 0x222FE2C VA: 0x222FE2C
	public void .ctor() { }

	// RVA: 0x222FEB4 Offset: 0x222FEB4 VA: 0x222FEB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x222FEBC Offset: 0x222FEBC VA: 0x222FEBC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
