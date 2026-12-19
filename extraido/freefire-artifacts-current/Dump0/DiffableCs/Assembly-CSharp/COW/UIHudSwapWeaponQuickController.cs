// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSwapWeaponQuickController : UIHudButtonBaseController // TypeDefIndex: 22098
{

	// Fields
	public const uint VISIBILITY_STATE_FOLLOWDRIVER = 268435456;
	private UIHudSwapWeaponQuickView m_View; // 0xB8
	private EChangeWeaponSetting m_Setting; // 0xC0

	// Methods

	// RVA: 0x39244C8 Offset: 0x39244C8 VA: 0x39244C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3924574 Offset: 0x3924574 VA: 0x3924574 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x39245FC Offset: 0x39245FC VA: 0x39245FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39248A4 Offset: 0x39248A4 VA: 0x39248A4
	private void InitIsNewUI() { }

	// RVA: 0x39249DC Offset: 0x39249DC VA: 0x39249DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3924AFC Offset: 0x3924AFC VA: 0x3924AFC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3924CE0 Offset: 0x3924CE0 VA: 0x3924CE0 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x3924D78 Offset: 0x3924D78 VA: 0x3924D78
	private void RefreshSkydivingSwapVisibility(UInt128 activeGroup) { }

	// RVA: 0x3924F40 Offset: 0x3924F40 VA: 0x3924F40
	private void OnFollowDriverStateChanged() { }

	// RVA: 0x39250FC Offset: 0x39250FC VA: 0x39250FC
	private void OnHudSettingChange() { }

	// RVA: 0x3924B70 Offset: 0x3924B70 VA: 0x3924B70
	private void UpdateShowTiming() { }

	// RVA: 0x3924C28 Offset: 0x3924C28 VA: 0x3924C28
	private void UpdateShowHide() { }

	// RVA: 0x3925164 Offset: 0x3925164 VA: 0x3925164
	public void .ctor() { }

	// RVA: 0x392516C Offset: 0x392516C VA: 0x392516C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3925174 Offset: 0x3925174 VA: 0x3925174
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x392517C Offset: 0x392517C VA: 0x392517C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3925184 Offset: 0x3925184 VA: 0x3925184
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}
