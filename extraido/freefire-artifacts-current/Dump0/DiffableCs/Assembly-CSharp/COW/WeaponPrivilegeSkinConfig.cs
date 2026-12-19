// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponPrivilegeSkinConfig : CSVBaseData, IGetId // TypeDefIndex: 12038
{

	// Fields
	public uint SkinID; // 0x10
	public ResourceID StackedKill; // 0x14
	public ResourceID TeamWipeoutTextBG; // 0x18
	public ResourceID KillerNameBG; // 0x1C
	public ResourceID TeamWipeOutIcon; // 0x20
	public ResourceID QuadraHeadShootKillIcon; // 0x24
	public ResourceID QuadraKillIcon; // 0x28
	public ResourceID TripleHeadShootKillIcon; // 0x2C
	public ResourceID TripleKillIcon; // 0x30
	public ResourceID DoubleHeadShootKillIcon; // 0x34
	public ResourceID DoubleKillIcon; // 0x38
	public ResourceID HeadShootKillIcon; // 0x3C
	public ResourceID KillIcon; // 0x40
	public ResourceID KnockDownIcon; // 0x44

	// Methods

	// RVA: 0x519DBA4 Offset: 0x519DBA4 VA: 0x519DBA4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519DC00 Offset: 0x519DC00 VA: 0x519DC00 Slot: 14
	public uint GetId() { }

	// RVA: 0x519DC58 Offset: 0x519DC58 VA: 0x519DC58 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519DCB0 Offset: 0x519DCB0 VA: 0x519DCB0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519DD08 Offset: 0x519DD08 VA: 0x519DD08 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519DF84 Offset: 0x519DF84 VA: 0x519DF84
	public void .ctor() { }

	// RVA: 0x519E00C Offset: 0x519E00C VA: 0x519E00C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519E058 Offset: 0x519E058 VA: 0x519E058
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519E060 Offset: 0x519E060 VA: 0x519E060
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519E068 Offset: 0x519E068 VA: 0x519E068
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
