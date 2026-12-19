// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UpdateCanSwitchContext : IEventContext // TypeDefIndex: 12223
{

	// Fields
	public readonly bool CanSwitch; // 0x10
	public readonly UIHudSwitchWeaponController.ESwitchWeaponType SwitchType; // 0x14
	public readonly bool HasSwitchType; // 0x18
	public readonly ResourceID ChangeIcon; // 0x1C
	public readonly bool HasChangeIcon; // 0x20
	public readonly string KeyTxt; // 0x28
	public readonly bool HasKeyTxt; // 0x30
	public readonly ResourceID ChangeSound; // 0x34
	public readonly bool HasChangeSound; // 0x38

	// Methods

	// RVA: 0x534BD84 Offset: 0x534BD84 VA: 0x534BD84
	public void .ctor(bool canSwitch) { }

	// RVA: 0x534BDDC Offset: 0x534BDDC VA: 0x534BDDC
	public void .ctor(bool canSwitch, UIHudSwitchWeaponController.ESwitchWeaponType switchType, string keyTxt) { }

	// RVA: 0x534BE48 Offset: 0x534BE48 VA: 0x534BE48
	public void .ctor(bool canSwitch, UIHudSwitchWeaponController.ESwitchWeaponType switchType, ResourceID changeIcon, string keyTxt, ResourceID changeSound) { }
}
