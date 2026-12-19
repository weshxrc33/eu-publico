// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetAgentECAData : CSVBaseData, IGetId // TypeDefIndex: 11797
{

	// Fields
	public string Key; // 0x10
	public uint Id; // 0x18
	public uint IsDefault; // 0x1C
	public uint Type; // 0x20

	// Methods

	// RVA: 0x4F2CD14 Offset: 0x4F2CD14 VA: 0x4F2CD14 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2CD70 Offset: 0x4F2CD70 VA: 0x4F2CD70 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2CDC8 Offset: 0x4F2CDC8 VA: 0x4F2CDC8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F2CE20 Offset: 0x4F2CE20 VA: 0x4F2CE20 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F2CE78 Offset: 0x4F2CE78 VA: 0x4F2CE78 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2CF60 Offset: 0x4F2CF60 VA: 0x4F2CF60
	public void .ctor() { }

	// RVA: 0x4F2CFE8 Offset: 0x4F2CFE8 VA: 0x4F2CFE8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2D034 Offset: 0x4F2D034 VA: 0x4F2D034
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F2D03C Offset: 0x4F2D03C VA: 0x4F2D03C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F2D044 Offset: 0x4F2D044 VA: 0x4F2D044
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
