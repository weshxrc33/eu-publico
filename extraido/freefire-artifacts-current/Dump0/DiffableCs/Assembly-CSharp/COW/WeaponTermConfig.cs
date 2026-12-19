// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponTermConfig : CSVBaseData, IGetId // TypeDefIndex: 12059
{

	// Fields
	public uint[] WeaponPropertyModifyIDs; // 0x10
	public string Desc; // 0x18
	public string Label; // 0x20
	public uint ID; // 0x28

	// Methods

	// RVA: 0x51A5910 Offset: 0x51A5910 VA: 0x51A5910 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A56E8 Offset: 0x51A56E8 VA: 0x51A56E8 Slot: 14
	public uint GetId() { }

	// RVA: 0x51A596C Offset: 0x51A596C VA: 0x51A596C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x51A59C4 Offset: 0x51A59C4 VA: 0x51A59C4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x51A5A1C Offset: 0x51A5A1C VA: 0x51A5A1C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51A5AF0 Offset: 0x51A5AF0 VA: 0x51A5AF0
	public void .ctor() { }

	// RVA: 0x51A5B78 Offset: 0x51A5B78 VA: 0x51A5B78
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51A5BC4 Offset: 0x51A5BC4 VA: 0x51A5BC4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x51A5BCC Offset: 0x51A5BCC VA: 0x51A5BCC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x51A5BD4 Offset: 0x51A5BD4 VA: 0x51A5BD4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
