// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCatapultLaunchButtonController : UIHudButtonBaseController, INotifyHudConfigChanged // TypeDefIndex: 27785
{

	// Fields
	private const float FireBtnBaseSize = 138;
	private UIHudCatapultLaunchView m_View; // 0xB8
	private bool m_UseFireBtnLayout; // 0xC0

	// Methods

	// RVA: 0x4F806D0 Offset: 0x4F806D0 VA: 0x4F806D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F8077C Offset: 0x4F8077C VA: 0x4F8077C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F80A00 Offset: 0x4F80A00 VA: 0x4F80A00 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x4F80A88 Offset: 0x4F80A88 VA: 0x4F80A88 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x4F80C64 Offset: 0x4F80C64 VA: 0x4F80C64
	private void SetVisibleState() { }

	// RVA: 0x4F810DC Offset: 0x4F810DC VA: 0x4F810DC
	private void OnUseTimeChanged() { }

	// RVA: 0x4F8132C Offset: 0x4F8132C VA: 0x4F8132C
	private void ShowTutorialFireCatapult() { }

	// RVA: 0x4F81000 Offset: 0x4F81000 VA: 0x4F81000
	private void RefreshLayout(bool useFireBtnLayout) { }

	// RVA: 0x4F81414 Offset: 0x4F81414 VA: 0x4F81414
	private void ApplyFireBtnLayout() { }

	// RVA: 0x4F8153C Offset: 0x4F8153C VA: 0x4F8153C
	private void ApplyLayout(string configName, float sizeRatio) { }

	// RVA: 0x4F818AC Offset: 0x4F818AC VA: 0x4F818AC Slot: 60
	public void NotifyHudConfigChanged(HudConfigItem config) { }

	// RVA: 0x4F8192C Offset: 0x4F8192C VA: 0x4F8192C
	public void .ctor() { }

	// RVA: 0x4F81934 Offset: 0x4F81934 VA: 0x4F81934
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F8193C Offset: 0x4F8193C VA: 0x4F8193C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
