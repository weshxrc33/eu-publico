// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudVehicleWeaponSwitchInfoController : UIBaseController // TypeDefIndex: 22264
{

	// Fields
	public UIHudVehicleWeaponSwitchInfoView m_View; // 0xB0
	private string EmptyWeaponSpriteIcon; // 0xB8
	private string EmptyAmmoSpriteIcon; // 0xC0
	private bool m_EmptyAmmo; // 0xC8
	private bool m_DisplayCleared; // 0xC9
	private LLKBKJNHFAO m_LastWeapon; // 0xD0
	private JBEPLCLMGNM m_LastVehicleWeapon; // 0xD8
	private int m_LastAmmoCapacity; // 0xE0
	private int m_LastAmmoLeft; // 0xE4
	private int m_LastAmmoLeftInClip; // 0xE8

	// Methods

	// RVA: 0x39FCCA0 Offset: 0x39FCCA0 VA: 0x39FCCA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x39FCD4C Offset: 0x39FCD4C VA: 0x39FCD4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39FCF80 Offset: 0x39FCF80 VA: 0x39FCF80 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x39FD1E0 Offset: 0x39FD1E0 VA: 0x39FD1E0
	private void Update() { }

	// RVA: 0x39FCFFC Offset: 0x39FCFFC VA: 0x39FCFFC
	private void ClearWeaponDisplay() { }

	[IDTag(1)]
	// RVA: 0x39FD7E4 Offset: 0x39FD7E4 VA: 0x39FD7E4
	private void SetIcon(string s) { }

	[IDTag(0)]
	// RVA: 0x39FD904 Offset: 0x39FD904 VA: 0x39FD904
	private void SetIcon(ResourceID id) { }

	[IDTag(1)]
	// RVA: 0x39FD9F0 Offset: 0x39FD9F0 VA: 0x39FD9F0
	private void SetWeaponIcon(LLKBKJNHFAO currentWeapon) { }

	[IDTag(0)]
	// RVA: 0x39FDA7C Offset: 0x39FDA7C VA: 0x39FDA7C
	private void SetWeaponIcon(JBEPLCLMGNM vWeapon) { }

	// RVA: 0x39FDB00 Offset: 0x39FDB00 VA: 0x39FDB00
	private bool HasIcon(JBEPLCLMGNM vWeapon) { }

	// RVA: 0x39FD3B4 Offset: 0x39FD3B4 VA: 0x39FD3B4
	private void UpdateWeaponIcon(JBEPLCLMGNM vehWeapon) { }

	[IDTag(1)]
	// RVA: 0x39FD580 Offset: 0x39FD580 VA: 0x39FD580
	private void UpdateAmmoDisplay(JBEPLCLMGNM vehWeapon) { }

	[IDTag(0)]
	// RVA: 0x39FDC34 Offset: 0x39FDC34 VA: 0x39FDC34
	private void UpdateAmmoDisplay(bool infinityAmmo) { }

	// RVA: 0x39FD6F4 Offset: 0x39FD6F4 VA: 0x39FD6F4
	private void UpdateAutoIcon(JBEPLCLMGNM vehWeapon) { }

	// RVA: 0x39FD11C Offset: 0x39FD11C VA: 0x39FD11C
	private void ShowAutoIcon(bool b) { }

	// RVA: 0x39FDF58 Offset: 0x39FDF58 VA: 0x39FDF58
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39FE008 Offset: 0x39FE008 VA: 0x39FE008
	private void <OnUIInit>b__11_0() { }

	// RVA: 0x39FE0A8 Offset: 0x39FE0A8 VA: 0x39FE0A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39FE0B0 Offset: 0x39FE0B0 VA: 0x39FE0B0
	public void <>iFixBaseProxy_OnUIOpen() { }
}
