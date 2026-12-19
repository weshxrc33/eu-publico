// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LinkEquipSetTimeData : CSVBaseData // TypeDefIndex: 11635
{

	// Fields
	public uint[] Builds; // 0x10
	public uint Id; // 0x18
	public string StringStartTime; // 0x20
	public string StringEndTime; // 0x28
	public uint Build1; // 0x30
	public uint Build2; // 0x34
	public uint Build3; // 0x38
	public uint Build4; // 0x3C

	// Properties
	public DateTime StartTime { get; }
	public DateTime EndTime { get; }

	// Methods

	// RVA: 0x4CAF650 Offset: 0x4CAF650 VA: 0x4CAF650
	public DateTime get_StartTime() { }

	// RVA: 0x4CAF6FC Offset: 0x4CAF6FC VA: 0x4CAF6FC
	public DateTime get_EndTime() { }

	// RVA: 0x4CAF7A8 Offset: 0x4CAF7A8 VA: 0x4CAF7A8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CAFA44 Offset: 0x4CAFA44 VA: 0x4CAFA44 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x4CAFB2C Offset: 0x4CAFB2C VA: 0x4CAFB2C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CAFB88 Offset: 0x4CAFB88 VA: 0x4CAFB88 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CAFCE0 Offset: 0x4CAFCE0 VA: 0x4CAFCE0
	public void .ctor() { }

	// RVA: 0x4CAFD68 Offset: 0x4CAFD68 VA: 0x4CAFD68
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4CAFD70 Offset: 0x4CAFD70 VA: 0x4CAFD70
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x4CAFD78 Offset: 0x4CAFD78 VA: 0x4CAFD78
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CAFDC4 Offset: 0x4CAFDC4 VA: 0x4CAFDC4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
