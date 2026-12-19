// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponTermAssignData : CSVBaseData, IGetId // TypeDefIndex: 12057
{

	// Fields
	public Dictionary<uint, uint> m_TermAssignMap; // 0x10
	public string term_desc; // 0x18
	public string term_icon; // 0x20
	public uint[] weapon_ids; // 0x28
	public uint weapon_term; // 0x30
	public uint id; // 0x34

	// Methods

	// RVA: 0x51A4E98 Offset: 0x51A4E98 VA: 0x51A4E98 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x51A4F70 Offset: 0x51A4F70 VA: 0x51A4F70
	public uint GetWeaponTermByWeaponId(uint weaponId) { }

	// RVA: 0x51A504C Offset: 0x51A504C VA: 0x51A504C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A4C70 Offset: 0x51A4C70 VA: 0x51A4C70 Slot: 14
	public uint GetId() { }

	// RVA: 0x51A50A8 Offset: 0x51A50A8 VA: 0x51A50A8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x51A5100 Offset: 0x51A5100 VA: 0x51A5100 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x51A5158 Offset: 0x51A5158 VA: 0x51A5158 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51A526C Offset: 0x51A526C VA: 0x51A526C
	public void .ctor() { }

	// RVA: 0x51A5324 Offset: 0x51A5324 VA: 0x51A5324
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x51A532C Offset: 0x51A532C VA: 0x51A532C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51A5378 Offset: 0x51A5378 VA: 0x51A5378
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x51A5380 Offset: 0x51A5380 VA: 0x51A5380
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x51A5388 Offset: 0x51A5388 VA: 0x51A5388
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
