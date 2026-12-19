// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomGameSettingData : CSVBaseData // TypeDefIndex: 11847
{

	// Fields
	public uint ID; // 0x10
	public uint[] GameSettingList; // 0x18
	public uint[] GameModes; // 0x20
	public bool IsCommonGameSetting; // 0x28
	public bool OverrideCommonSetting; // 0x29

	// Methods

	// RVA: 0x500A3EC Offset: 0x500A3EC VA: 0x500A3EC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x500A448 Offset: 0x500A448 VA: 0x500A448 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x500A638 Offset: 0x500A638 VA: 0x500A638
	public void .ctor() { }

	// RVA: 0x500A6C0 Offset: 0x500A6C0 VA: 0x500A6C0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x500A70C Offset: 0x500A70C VA: 0x500A70C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
