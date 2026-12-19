// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBloodMoonDeathProgressController : UIBaseController // TypeDefIndex: 14663
{

	// Fields
	private const uint VISIBILITY_STATE_INTERACT_CONFLICT = 268435456;
	private UIHudBloodMoonDeathProgress_NB2RE_GPView m_View; // 0xB0
	private UIHudBloodMoonDeathProgressController.EConflictUI m_ConflictMask; // 0xB8

	// Methods

	// RVA: 0x167EB68 Offset: 0x167EB68 VA: 0x167EB68
	public static ResourceID GetResourceID() { }

	// RVA: 0x167EC14 Offset: 0x167EC14 VA: 0x167EC14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x167CED8 Offset: 0x167CED8 VA: 0x167CED8
	public static string FormatProgress(int deathCount, int deathTarget) { }

	// RVA: 0x167EF2C Offset: 0x167EF2C VA: 0x167EF2C
	public void SetProgress(int deathCount, int deathTarget) { }

	// RVA: 0x167F020 Offset: 0x167F020 VA: 0x167F020
	private void OnLockAirDropProgressShow(bool show) { }

	// RVA: 0x167F0DC Offset: 0x167F0DC VA: 0x167F0DC
	private void SetConflict(UIHudBloodMoonDeathProgressController.EConflictUI conflictUI, bool active) { }

	// RVA: 0x167F178 Offset: 0x167F178 VA: 0x167F178
	public void .ctor() { }

	// RVA: 0x167F200 Offset: 0x167F200 VA: 0x167F200
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
private enum EConflictUI // TypeDefIndex: 14662
{

	// Fields
	public int value__; // 0x0
	public const UIHudBloodMoonDeathProgressController.EConflictUI None = 0;
	public const UIHudBloodMoonDeathProgressController.EConflictUI LockAirDropInfo = 1;
}
