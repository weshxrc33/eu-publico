// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWeaponRack : UIBaseModel // TypeDefIndex: 27467
{

	// Fields
	public List<uint> EquipedWeapponIds; // 0x20
	public List<uint> LastEquipedWeaponIds; // 0x28
	public const uint PropID_Add_Success = 2;
	public const uint PropID_Del_Success = 4;
	public const int SLOTCOUNT = 3;
	public const string HDWEAPONRACKGUIDE = "HDWEAPONRACKGUIDE_";
	[CompilerGenerated]
	private bool <GetDataAfterLogin>k__BackingField; // 0x30

	// Properties
	public bool GetDataAfterLogin { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4E147B8 Offset: 0x4E147B8 VA: 0x4E147B8
	public bool get_GetDataAfterLogin() { }

	[CompilerGenerated]
	// RVA: 0x4E147C0 Offset: 0x4E147C0 VA: 0x4E147C0
	private void set_GetDataAfterLogin(bool value) { }

	// RVA: 0x4E147C8 Offset: 0x4E147C8 VA: 0x4E147C8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4E14828 Offset: 0x4E14828 VA: 0x4E14828 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4E148F4 Offset: 0x4E148F4 VA: 0x4E148F4
	public void AddWeapon(uint slot, uint weapon_id) { }

	// RVA: 0x4E14D88 Offset: 0x4E14D88 VA: 0x4E14D88
	public void DelWeapon(uint slot, uint weapon_id) { }

	// RVA: 0x4E14E7C Offset: 0x4E14E7C VA: 0x4E14E7C
	public void ProcessDesc(WeaponRackRes res) { }

	// RVA: 0x4E151EC Offset: 0x4E151EC VA: 0x4E151EC
	public void RequestUpdateWeaponList() { }

	// RVA: 0x4E15550 Offset: 0x4E15550 VA: 0x4E15550
	public void RefreshDataAfterUpdateWeaponSkin(uint lastID, uint currentID) { }

	// RVA: 0x4E15724 Offset: 0x4E15724 VA: 0x4E15724
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4E157D4 Offset: 0x4E157D4 VA: 0x4E157D4
	private void <RequestUpdateWeaponList>b__15_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4E158DC Offset: 0x4E158DC VA: 0x4E158DC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
