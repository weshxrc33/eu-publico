// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionGuideData : CSVBaseData, IGetId // TypeDefIndex: 11366
{

	// Fields
	public uint Id; // 0x10
	public uint Type; // 0x14
	public uint SubType; // 0x18
	public uint CollectionType; // 0x1C
	public string Desc; // 0x20
	public uint Gopos; // 0x28
	public string SubGopos; // 0x30
	public uint ItemId; // 0x38

	// Methods

	// RVA: 0x4639168 Offset: 0x4639168 VA: 0x4639168 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x46391C4 Offset: 0x46391C4 VA: 0x46391C4 Slot: 14
	public uint GetId() { }

	// RVA: 0x463921C Offset: 0x463921C VA: 0x463921C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x463945C Offset: 0x463945C VA: 0x463945C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x46395B0 Offset: 0x46395B0 VA: 0x46395B0
	public void .ctor() { }

	// RVA: 0x4639638 Offset: 0x4639638 VA: 0x4639638
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4639684 Offset: 0x4639684 VA: 0x4639684
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x463968C Offset: 0x463968C VA: 0x463968C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
