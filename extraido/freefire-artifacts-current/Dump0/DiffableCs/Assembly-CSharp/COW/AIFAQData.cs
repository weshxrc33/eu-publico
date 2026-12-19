// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIFAQData : CSVBaseData, IGetId // TypeDefIndex: 11228
{

	// Fields
	public uint id; // 0x10
	public string ApiName; // 0x18
	public string ApiDesc; // 0x20
	public string Input; // 0x28
	public uint AnchorPoint; // 0x30
	public int[] AnchorPointPosition; // 0x38
	public uint Scene; // 0x40

	// Methods

	// RVA: 0x43E1700 Offset: 0x43E1700 VA: 0x43E1700 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E175C Offset: 0x43E175C VA: 0x43E175C Slot: 14
	public uint GetId() { }

	// RVA: 0x43E17B4 Offset: 0x43E17B4 VA: 0x43E17B4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43E180C Offset: 0x43E180C VA: 0x43E180C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43E1864 Offset: 0x43E1864 VA: 0x43E1864 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E19C8 Offset: 0x43E19C8 VA: 0x43E19C8
	public void .ctor() { }

	// RVA: 0x43E1A50 Offset: 0x43E1A50 VA: 0x43E1A50
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E1A9C Offset: 0x43E1A9C VA: 0x43E1A9C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43E1AA4 Offset: 0x43E1AA4 VA: 0x43E1AA4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43E1AAC Offset: 0x43E1AAC VA: 0x43E1AAC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
