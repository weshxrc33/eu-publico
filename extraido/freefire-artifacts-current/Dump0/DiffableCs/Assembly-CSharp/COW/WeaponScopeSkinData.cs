// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponScopeSkinData : CSVBaseData, IGetId // TypeDefIndex: 12039
{

	// Fields
	public uint ItemID; // 0x10
	public ResourceID HudSightVFX_Eight; // 0x14
	public ResourceID HudSightOpeningVFX_Eight; // 0x18
	public ResourceID HudSightVFX_Four; // 0x1C
	public ResourceID HudSightOpeningVFX_Four; // 0x20
	public ResourceID HudSightVFX; // 0x24
	public ResourceID HudSightOpeningVFX; // 0x28
	public ResourceID HudSightVFX_Reddot; // 0x2C
	public ResourceID HudSightOpeningVFX_Reddot; // 0x30
	public ResourceID HudSightReskinSight; // 0x34
	public ResourceID HudSightReskinOpening; // 0x38
	public ResourceID HudSightReskin_Thermal; // 0x3C
	public ResourceID HudSightReskin_Eight; // 0x40
	public ResourceID HudSightReskin_Four; // 0x44
	public ResourceID HudSightReskin_Two; // 0x48
	public ResourceID HudSightReskin_Reddot; // 0x4C

	// Methods

	// RVA: 0x519E070 Offset: 0x519E070 VA: 0x519E070 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519E0CC Offset: 0x519E0CC VA: 0x519E0CC Slot: 14
	public uint GetId() { }

	// RVA: 0x519E124 Offset: 0x519E124 VA: 0x519E124 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519E17C Offset: 0x519E17C VA: 0x519E17C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519E1D4 Offset: 0x519E1D4 VA: 0x519E1D4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519E490 Offset: 0x519E490 VA: 0x519E490
	public void .ctor() { }

	// RVA: 0x519E518 Offset: 0x519E518 VA: 0x519E518
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519E564 Offset: 0x519E564 VA: 0x519E564
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519E56C Offset: 0x519E56C VA: 0x519E56C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519E574 Offset: 0x519E574 VA: 0x519E574
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
