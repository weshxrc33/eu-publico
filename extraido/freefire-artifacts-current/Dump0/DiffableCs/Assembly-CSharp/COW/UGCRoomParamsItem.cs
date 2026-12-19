// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCRoomParamsItem : CSVBaseData, IGetId // TypeDefIndex: 13773
{

	// Fields
	public uint ID; // 0x10
	public string Name; // 0x18
	public DCJIINBALOC Type; // 0x20

	// Methods

	// RVA: 0x68FAEA0 Offset: 0x68FAEA0 VA: 0x68FAEA0
	public void .ctor() { }

	// RVA: 0x68FAF0C Offset: 0x68FAF0C VA: 0x68FAF0C Slot: 14
	public uint GetId() { }

	// RVA: 0x68FAF64 Offset: 0x68FAF64 VA: 0x68FAF64 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x68FAFE4 Offset: 0x68FAFE4 VA: 0x68FAFE4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x68FB148 Offset: 0x68FB148 VA: 0x68FB148
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x68FB194 Offset: 0x68FB194 VA: 0x68FB194
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
