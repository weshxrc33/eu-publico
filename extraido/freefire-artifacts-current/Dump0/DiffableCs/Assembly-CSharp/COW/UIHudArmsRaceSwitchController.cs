// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudArmsRaceSwitchController : UIBaseController // TypeDefIndex: 15894
{

	// Fields
	private UIHudArmsRaceSwitchView m_View; // 0xB0
	private uint m_LastDisplayWeaponDataID; // 0xB8

	// Methods

	// RVA: 0x1B35D04 Offset: 0x1B35D04 VA: 0x1B35D04
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B35DB0 Offset: 0x1B35DB0 VA: 0x1B35DB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B363D4 Offset: 0x1B363D4 VA: 0x1B363D4
	private bool IsHoldingFist(Player p) { }

	// RVA: 0x1B364AC Offset: 0x1B364AC VA: 0x1B364AC
	private int GetCurrentArmsWeaponDataID() { }

	// RVA: 0x1B36600 Offset: 0x1B36600 VA: 0x1B36600
	private LLKBKJNHFAO FindArmsRaceWeapon(Player p) { }

	// RVA: 0x1B36A14 Offset: 0x1B36A14 VA: 0x1B36A14
	private bool IsCurrentArmsWeaponMelee() { }

	// RVA: 0x1B360D8 Offset: 0x1B360D8 VA: 0x1B360D8
	private void UpdateDisplay() { }

	// RVA: 0x1B36AE8 Offset: 0x1B36AE8 VA: 0x1B36AE8
	private void OnSwitchClick() { }

	// RVA: 0x1B36C98 Offset: 0x1B36C98 VA: 0x1B36C98
	private void OnPlayerARMLevelUpdate(int value) { }

	// RVA: 0x1B36CF8 Offset: 0x1B36CF8 VA: 0x1B36CF8
	private void OnItemOnHandChanged() { }

	// RVA: 0x1B36D50 Offset: 0x1B36D50 VA: 0x1B36D50
	private void OnArmsInfoReady() { }

	// RVA: 0x1B36DA8 Offset: 0x1B36DA8 VA: 0x1B36DA8
	public void .ctor() { }

	// RVA: 0x1B36E30 Offset: 0x1B36E30 VA: 0x1B36E30
	public void <>iFixBaseProxy_OnUIInit() { }
}
