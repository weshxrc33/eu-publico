// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSkinBaseInfo : CollectionBaseInfo, IComparable<WeaponSkinBaseInfo> // TypeDefIndex: 25667
{

	// Fields
	public WeaponSkinData weapon_skin_data; // 0x30
	public uint weapon_id; // 0x38
	public uint custom_unique_id; // 0x3C

	// Methods

	// RVA: 0x477DADC Offset: 0x477DADC VA: 0x477DADC
	public void .ctor() { }

	// RVA: 0x477DAE4 Offset: 0x477DAE4 VA: 0x477DAE4
	public void .ctor(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x477DD08 Offset: 0x477DD08 VA: 0x477DD08
	public static WeaponSkinBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477DDA4 Offset: 0x477DDA4 VA: 0x477DDA4
	public static WeaponSkinBaseInfo op_Implicit(WeaponSkinData data) { }

	// RVA: 0x477DE48 Offset: 0x477DE48 VA: 0x477DE48 Slot: 3
	public override string ToString() { }

	// RVA: 0x477E06C Offset: 0x477E06C VA: 0x477E06C Slot: 6
	public int CompareTo(WeaponSkinBaseInfo other) { }

	// RVA: 0x477E0D8 Offset: 0x477E0D8 VA: 0x477E0D8
	public string <>iFixBaseProxy_ToString() { }
}
