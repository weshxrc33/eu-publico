// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MatchResultShareDataConfig : CSVBaseData, IGetId // TypeDefIndex: 11683
{

	// Fields
	public string Key; // 0x10
	public uint ShowParam4; // 0x18
	public uint ShowParam3; // 0x1C
	public uint ShowParam2; // 0x20
	public uint ShowParam1; // 0x24
	public uint RankParam; // 0x28
	public uint Sortid; // 0x2C
	public uint id; // 0x30
	public uint Type; // 0x34
	public uint Gamemode; // 0x38
	public uint TopParam; // 0x3C

	// Methods

	// RVA: 0x4DD8CFC Offset: 0x4DD8CFC VA: 0x4DD8CFC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DD8D58 Offset: 0x4DD8D58 VA: 0x4DD8D58 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DD8DB0 Offset: 0x4DD8DB0 VA: 0x4DD8DB0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DD8E08 Offset: 0x4DD8E08 VA: 0x4DD8E08 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DD8E60 Offset: 0x4DD8E60 VA: 0x4DD8E60 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DD902C Offset: 0x4DD902C VA: 0x4DD902C
	public void .ctor() { }

	// RVA: 0x4DD90B4 Offset: 0x4DD90B4 VA: 0x4DD90B4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DD9100 Offset: 0x4DD9100 VA: 0x4DD9100
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DD9108 Offset: 0x4DD9108 VA: 0x4DD9108
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DD9110 Offset: 0x4DD9110 VA: 0x4DD9110
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
