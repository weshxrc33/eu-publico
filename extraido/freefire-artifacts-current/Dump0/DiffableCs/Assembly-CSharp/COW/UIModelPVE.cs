// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelPVE : UIBaseModel // TypeDefIndex: 26859
{

	// Fields
	private uint m_PVEPrimaryWeaponSkin; // 0x1C
	private uint m_SyncExpiredWeapon; // 0x20
	public const uint PropID_PrimaryWeapon_Updated = 2;

	// Methods

	// RVA: 0x4C047B4 Offset: 0x4C047B4 VA: 0x4C047B4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C04814 Offset: 0x4C04814 VA: 0x4C04814 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4C04884 Offset: 0x4C04884 VA: 0x4C04884 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C04968 Offset: 0x4C04968 VA: 0x4C04968
	public uint PrimaryWeapon() { }

	// RVA: 0x4C04A88 Offset: 0x4C04A88 VA: 0x4C04A88
	public void ChoosePVEPrimaryWeapon(uint weapon, ulong groupid = 0, bool showTips = true, uint httpOption = 0) { }

	// RVA: 0x4C04CEC Offset: 0x4C04CEC VA: 0x4C04CEC
	public uint[] AllPVEWeapons() { }

	// RVA: 0x4C04D80 Offset: 0x4C04D80 VA: 0x4C04D80
	public void UpdateWeapon(uint weaponID) { }

	// RVA: 0x4C05060 Offset: 0x4C05060 VA: 0x4C05060
	public static bool IsPVEMode(uint gameMode) { }

	// RVA: 0x4C050B4 Offset: 0x4C050B4 VA: 0x4C050B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4C050BC Offset: 0x4C050BC VA: 0x4C050BC
	private void <UpdateWeapon>b__9_0() { }

	// RVA: 0x4C05184 Offset: 0x4C05184 VA: 0x4C05184
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4C0518C Offset: 0x4C0518C VA: 0x4C0518C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 26858
{

	// Fields
	public UIModelPVE <>4__this; // 0x10
	public bool showTips; // 0x18
	public uint weapon; // 0x1C

	// Methods

	// RVA: 0x4C04CE4 Offset: 0x4C04CE4 VA: 0x4C04CE4
	public void .ctor() { }

	// RVA: 0x4C05194 Offset: 0x4C05194 VA: 0x4C05194
	internal void <ChoosePVEPrimaryWeapon>b__0(HttpErrorCode errorCode, object res) { }
}
